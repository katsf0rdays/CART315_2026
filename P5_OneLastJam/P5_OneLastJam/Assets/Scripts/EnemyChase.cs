using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyChase : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 1.5f;
    public float heightOffset = 0.5f;

    [Header("Visual Contact Shake")]
    public float maxSightDistance = 15f;
    public float minShakeIntensity = 0.03f;
    public float maxShakeIntensity = 0.25f;
    public LayerMask wallLayerMask;

    [Header("Visual Contact Audio")]
    public AudioSource sightAudioSource;
    public AudioClip spotSound;
    [Range(0f, 1f)]
    public float maxSpotVolume = 1f;
    public float totalPlayDuration = 10f;
    public float fadeOutDuration = 3f;
    [Tooltip("Minimum seconds before the sound can re-trigger if the player looks away and back")]
    public float soundCooldown = 10f;

    private MazeGenerator mazeGenerator;
    private Transform playerTransform;
    private float cellSize;

    private List<Vector2Int> currentPath = new List<Vector2Int>();
    private float pathUpdateTimer = 0f;
    private bool isGameOver = false;

    private bool wasLookingAtCube = false;
    private float lastSoundTime = -999f;
    private Coroutine audioFadeCoroutine;

    private void Awake()
    {
        if (sightAudioSource == null)
        {
            sightAudioSource = GetComponent<AudioSource>();
        }
    }

    // Called by MazeRenderer right after spawning
    public void Init(MazeGenerator generator, Transform player, float size)
    {
        mazeGenerator = generator;
        playerTransform = player;
        cellSize = size;
        //endGameScreen = gameOverUI;
    }

    private void Update()
    {
        if (isGameOver || mazeGenerator == null || playerTransform == null) return;
        CheckVisualContact(); 

        // Recalculate path to player every 0.5 seconds
        pathUpdateTimer -= Time.deltaTime;
        if (pathUpdateTimer <= 0f)
        {
            pathUpdateTimer = 0.5f;
            Vector2Int myCell = WorldToGrid(transform.position);
            Vector2Int playerCell = WorldToGrid(playerTransform.position);
            currentPath = FindPath(myCell, playerCell);
        }

        MoveAlongPath();
    }

    private void MoveAlongPath()
    {
        if (currentPath == null || currentPath.Count == 0) return;

        Vector3 targetPos;

        if (currentPath.Count >= 2)
        {
            // Move toward the center of the next cell in the path
            Vector2Int nextCell = currentPath[1];
            targetPos = GridToWorld(nextCell);

            if (Vector3.Distance(transform.position, targetPos) < 0.05f)
            {
                currentPath.RemoveAt(0);
            }
        }
        else
        {
            // Cube is in the exact same cell as the player: move directly at the player!
            targetPos = new Vector3(playerTransform.position.x, heightOffset, playerTransform.position.z);
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    }

    // Breadth-First Search using your exact wall data
    private List<Vector2Int> FindPath(Vector2Int start, Vector2Int target)
    {
        MazeCell[,] maze = mazeGenerator.GetMaze();
        int width = mazeGenerator.mazeWidth;
        int height = mazeGenerator.mazeHeight;

        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();

        queue.Enqueue(start);
        cameFrom[start] = start;

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            if (current == target) break;

            foreach (Vector2Int neighbor in GetValidNeighbors(current, maze, width, height))
            {
                if (!cameFrom.ContainsKey(neighbor))
                {
                    queue.Enqueue(neighbor);
                    cameFrom[neighbor] = current;
                }
            }
        }

        // Reconstruct path
        List<Vector2Int> path = new List<Vector2Int>();
        if (!cameFrom.ContainsKey(target)) return path;

        Vector2Int step = target;
        while (step != start)
        {
            path.Add(step);
            step = cameFrom[step];
        }
        path.Add(start);
        path.Reverse();
        return path;

    }

    // Checks wall flags matching MazeRenderer's exact coordinate logic
    private List<Vector2Int> GetValidNeighbors(Vector2Int cell, MazeCell[,] maze, int width, int height)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();
        int x = cell.x;
        int y = cell.y;

        // Up (y + 1): Blocked if current cell has a topWall
        if (y + 1 < height && !maze[x, y].topWall)
            neighbors.Add(new Vector2Int(x, y + 1));

        // Down (y - 1): Blocked if the cell below has a topWall
        if (y - 1 >= 0 && !maze[x, y - 1].topWall)
            neighbors.Add(new Vector2Int(x, y - 1));

        // Left (x - 1): Blocked if current cell has a leftWall
        if (x - 1 >= 0 && !maze[x, y].leftWall)
            neighbors.Add(new Vector2Int(x - 1, y));

        // Right (x + 1): Blocked if the cell to the right has a leftWall
        if (x + 1 < width && !maze[x + 1, y].leftWall)
            neighbors.Add(new Vector2Int(x + 1, y));

        return neighbors;
    }
    private Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.Clamp(Mathf.RoundToInt(worldPos.x / cellSize), 0, mazeGenerator.mazeWidth - 1);
        int y = Mathf.Clamp(Mathf.RoundToInt(worldPos.z / cellSize), 0, mazeGenerator.mazeHeight - 1);
        return new Vector2Int(x, y);
    }

    private Vector3 GridToWorld(Vector2Int gridPos)
    {
        return new Vector3(gridPos.x * cellSize, heightOffset, gridPos.y * cellSize);
    }

    // Trigger End Game Screen when touching the player
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform == playerTransform || other.CompareTag("Player"))
        {
            isGameOver = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

            // Unlock cursor for UI interaction
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void CheckVisualContact()
    {
        Camera playerCam = Camera.main;
        if (playerCam == null) return;

        bool isLookingAtCube = false;
        Vector3 dirToCube = transform.position - playerCam.transform.position;
        float distance = dirToCube.magnitude;

        // Checks sight range & checks camera field of view (without returning early)
        if (distance <= maxSightDistance)
        {
            Vector3 viewportPos = playerCam.WorldToViewportPoint(transform.position);
            bool inFrontOfCamera = viewportPos.z > 0f &&
                                   viewportPos.x >= 0f && viewportPos.x <= 1f &&
                                   viewportPos.y >= 0f && viewportPos.y <= 1f;

            // 3. Raycast to verify no maze wall is blocking the player's view
            if (inFrontOfCamera && !Physics.Raycast(playerCam.transform.position, dirToCube.normalized, distance, wallLayerMask))
            {
                isLookingAtCube = true;

                if (CameraShake.Instance != null)
                {
                    float proximity = 1f - Mathf.Clamp01(distance / maxSightDistance);
                    float intensity = Mathf.Lerp(minShakeIntensity, maxShakeIntensity, proximity);
                    CameraShake.Instance.Shake(intensity);
                }
            }
        }

        // Start the 10-second play & fade coroutine on the exact frame visual contact begins
        if (isLookingAtCube && !wasLookingAtCube && Time.time >= lastSoundTime + soundCooldown)
        {
            if (sightAudioSource != null && spotSound != null)
            {
                if (audioFadeCoroutine != null)
                {
                    StopCoroutine(audioFadeCoroutine);
                }
                audioFadeCoroutine = StartCoroutine(PlayAndFadeSound());
                lastSoundTime = Time.time;
            }
        }

        //Updates at the end so looking away properly resets the trigger
        wasLookingAtCube = isLookingAtCube;
    }
    private IEnumerator PlayAndFadeSound()
    {
        sightAudioSource.clip = spotSound;
        sightAudioSource.volume = maxSpotVolume;
        sightAudioSource.loop = true; // Loops automatically if the clip is shorter than 10 seconds
        sightAudioSource.Play();

        float fullVolumeDuration = Mathf.Max(0f, totalPlayDuration - fadeOutDuration);
        yield return new WaitForSeconds(fullVolumeDuration);

        float elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            sightAudioSource.volume = Mathf.Lerp(maxSpotVolume, 0f, elapsed / fadeOutDuration);
            yield return null;
        }

        sightAudioSource.volume = 0f;
        sightAudioSource.Stop();
        audioFadeCoroutine = null;
    }

    public void IncreaseSpeed(float amount)
    {
        moveSpeed += amount;
    }
}

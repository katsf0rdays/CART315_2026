using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyChase : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 1.5f;
    public float heightOffset = 0.5f;

    [Header("UI Reference")]
    public GameObject endGameScreen;

    [Header("Visual Contact Shake")]
    public float maxSightDistance = 15f;
    public float minShakeIntensity = 0.03f;
    public float maxShakeIntensity = 0.25f;
    public LayerMask wallLayerMask;

    private MazeGenerator mazeGenerator;
    private Transform playerTransform;
    private float cellSize;

    private List<Vector2Int> currentPath = new List<Vector2Int>();
    private float pathUpdateTimer = 0f;
    private bool isGameOver = false;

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
        // Index 0 is the current cell, Index 1 is the next step
        if (currentPath == null || currentPath.Count < 2) return;

        Vector2Int nextCell = currentPath[1];
        Vector3 targetPos = GridToWorld(nextCell);

        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        // If we reached the center of the next cell, remove the old cell from the path
        if (Vector3.Distance(transform.position, targetPos) < 0.05f)
        {
            currentPath.RemoveAt(0);
        }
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
            if (endGameScreen != null)
            {
                endGameScreen.SetActive(true);
            }
            // Unlock cursor for UI interaction
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void CheckVisualContact()
    {
        Camera playerCam = Camera.main;
        if (playerCam == null || CameraShake.Instance == null) return;

        Vector3 dirToCube = transform.position - playerCam.transform.position;
        float distance = dirToCube.magnitude;

        // 1. Check if within sight range
        if (distance > maxSightDistance) return;

        // 2. Check if cube is inside the camera's field of view
        Vector3 viewportPos = playerCam.WorldToViewportPoint(transform.position);
        bool inFrontOfCamera = viewportPos.z > 0f &&
                               viewportPos.x >= 0f && viewportPos.x <= 1f &&
                               viewportPos.y >= 0f && viewportPos.y <= 1f;

        if (!inFrontOfCamera) return;

        // 3. Raycast to verify no maze wall is blocking the player's view
        if (!Physics.Raycast(playerCam.transform.position, dirToCube.normalized, distance, wallLayerMask))
        {
            // Closer cube = stronger shake
            float proximity = 1f - Mathf.Clamp01(distance / maxSightDistance);
            float intensity = Mathf.Lerp(minShakeIntensity, maxShakeIntensity, proximity);
            CameraShake.Instance.Shake(intensity);
        }
    }
}

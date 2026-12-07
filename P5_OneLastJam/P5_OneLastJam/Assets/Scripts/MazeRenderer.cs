using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class MazeRenderer : MonoBehaviour
{
    [SerializeField] MazeGenerator mazeGenerator;
    [SerializeField] GameObject MazeCellPrefab;
    public float CellSize = 1f;

    [Header("Enemy Spawning")]
    [SerializeField] GameObject chaserCubePrefab;

    [Header("Player Spawning")]
    [SerializeField] Transform playerTransform; 
    [SerializeField] float playerSpawnHeight = 0f; // Prevents falling through the floor


    [Header("Orb Spawning")]
    [SerializeField] GameObject orbPrefab;
    [SerializeField] int numberOfOrbs = 10;
    [SerializeField] float orbHeight = 0.5f;

    [Header("Exit Settings")]
    [SerializeField] Material exitWallMaterial;

    private struct OuterWallCandidate
    {
        public MazeCellObject cellObj;
        public int x, y;
        public bool top, bottom, right, left;
        public Direction exitSide;
    }

    private GameObject exitWall;
    private List<OuterWallCandidate> outerWallCandidates = new List<OuterWallCandidate>();


    private void Start()
    {
        MazeCell[,] maze = mazeGenerator.GetMaze(); 

        //Loop through every cell in the maze 
        for (int x = 0; x < mazeGenerator.mazeWidth; x++)
        {
            for (int y = 0; y < mazeGenerator.mazeHeight; y++)
            {
                //Instantiate a new maze cell prefab as a child of the Maze Renderer object
                GameObject newCell = Instantiate(MazeCellPrefab, new Vector3((float) x * CellSize, 0f, (float) y * CellSize), Quaternion.identity, transform);

                //Get a reference to the cell's MazeCellPrefab script 
                MazeCellObject mazeCell = newCell.GetComponent<MazeCellObject>();

                //Determine which walls need to be active
                bool top = maze[x, y].topWall;
                bool left = maze[x, y].leftWall;

                //Bottom and right walls are deactivated by default unless we are at the bottom or right edge of the maze
                bool right = false;
                bool bottom = false;
                if (x == mazeGenerator.mazeWidth - 1) right = true;
                if (y == 0) bottom = true;

                mazeCell.Init(top, bottom, right, left);

                if (x == 0)
                    outerWallCandidates.Add(new OuterWallCandidate { cellObj = mazeCell, x = x, y = y, top = top, bottom = bottom, right = right, left = left, exitSide = Direction.Left });
                if (x == mazeGenerator.mazeWidth - 1)
                    outerWallCandidates.Add(new OuterWallCandidate { cellObj = mazeCell, x = x, y = y, top = top, bottom = bottom, right = right, left = left, exitSide = Direction.Right });
                if (y == 0)
                    outerWallCandidates.Add(new OuterWallCandidate { cellObj = mazeCell, x = x, y = y, top = top, bottom = bottom, right = right, left = left, exitSide = Direction.Down });
                if (y == mazeGenerator.mazeHeight - 1)
                    outerWallCandidates.Add(new OuterWallCandidate { cellObj = mazeCell, x = x, y = y, top = top, bottom = bottom, right = right, left = left, exitSide = Direction.Up });
            
            }
        }

        Vector2Int centerCell = SpawnPlayerInCenter();
        SpawnOrbs();
        SpawnChaser(maze);
    }

    private void SpawnChaser(MazeCell[,] mazeData)
    {
        if (chaserCubePrefab == null) return;

        // Spawn at corner (0, 0), farthest from the center player spawn
        Vector2Int cornerCell = new Vector2Int(0, 0);
        float spawnY = chaserCubePrefab.GetComponent<EnemyChase>().heightOffset;
        Vector3 spawnPos = new Vector3(cornerCell.x * CellSize, spawnY, cornerCell.y * CellSize);

        GameObject chaserObj = Instantiate(chaserCubePrefab, spawnPos, Quaternion.identity, transform);
        EnemyChase chaser = chaserObj.GetComponent<EnemyChase>();

        if (chaser != null)
        {
            chaser.Init(mazeGenerator, playerTransform, CellSize);
        }
    }

    //Spawns player in the middle of the maze
    private Vector2Int SpawnPlayerInCenter()
    {
        int midX = mazeGenerator.mazeWidth / 2;
        int midY = mazeGenerator.mazeHeight / 2;
        Vector2Int centerCell = new Vector2Int(midX, midY);

        if (playerTransform != null)
        {
            Vector3 centerWorldPos = new Vector3(
                midX * CellSize,
                playerSpawnHeight,
                midY * CellSize
            );

            // Disable CharacterController briefly so Unity allows teleporting the player
            CharacterController cc = playerTransform.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            playerTransform.position = centerWorldPos;

            if (cc != null) cc.enabled = true;
        }
        else
        {
            Debug.LogWarning("Player Transform is not assigned in the Inspector!");
        }

        return centerCell;
    }

    private void SpawnOrbs()
    {
        //Collect all valid cell coordinates
        List<Vector2Int> availableCells = new List<Vector2Int>();
        for (int x = 0; x < mazeGenerator.mazeWidth; x++)
        {
            for (int y = 0; y < mazeGenerator.mazeHeight; y++)
            {
                // Skip the player's starting cell
                if (x == mazeGenerator.startX && y == mazeGenerator.startY) continue;

                availableCells.Add(new Vector2Int(x, y));
            }
        }

        if (availableCells.Count == 0) return;

        int spawnCount = Mathf.Min(numberOfOrbs, availableCells.Count);
        List<Vector2Int> chosenCells = new List<Vector2Int>();

        //Pick the very first orb position randomly
        int firstIndex = Random.Range(0, availableCells.Count);
        chosenCells.Add(availableCells[firstIndex]);
        availableCells.RemoveAt(firstIndex);

        //Pick remaining orbs using Farthest-Point Sampling
        while (chosenCells.Count < spawnCount)
        {
            int bestCellIndex = -1;
            float maxMinDistance = -1f;

            for (int i = 0; i < availableCells.Count; i++)
            {
                float minDistanceToChosen = float.MaxValue;

                // Find the distance to the closest already-placed orb
                for (int j = 0; j < chosenCells.Count; j++)
                {
                    float dist = Vector2Int.Distance(availableCells[i], chosenCells[j]);
                    if (dist < minDistanceToChosen)
                    {
                        minDistanceToChosen = dist;
                    }
                }

                // Keep track of the cell that is farthest from its nearest orb
                if (minDistanceToChosen > maxMinDistance)
                {
                    maxMinDistance = minDistanceToChosen;
                    bestCellIndex = i;
                }
            }

            if (bestCellIndex != -1)
            {
                chosenCells.Add(availableCells[bestCellIndex]);
                availableCells.RemoveAt(bestCellIndex);
            }
            else
            {
                break;
            }
        }

        //Instantiate all orbs at the exact center of the chosen cells
        foreach (Vector2Int cell in chosenCells)
        {
            Vector3 spawnPos = new Vector3(
                cell.x * CellSize,
                orbHeight,
                cell.y * CellSize
            );

            Instantiate(orbPrefab, spawnPos, Quaternion.identity, transform);
        }
    }
    public void OpenRandomExit()
    {
       Debug.Log($"[EXIT DEBUG] OpenRandomExit triggered! Candidates: {outerWallCandidates.Count}");
        if (outerWallCandidates.Count == 0) return;

        OuterWallCandidate chosen = outerWallCandidates[Random.Range(0, outerWallCandidates.Count)];
       Debug.Log($"[EXIT DEBUG] Selected cell ({chosen.x}, {chosen.y}) side: {chosen.exitSide}", chosen.cellObj.gameObject);

        Vector3 exitOffset = chosen.exitSide switch
        {
            Direction.Left => new Vector3(-CellSize, 0f, 0f),
            Direction.Right => new Vector3(CellSize, 0f, 0f),
            Direction.Down => new Vector3(0f, 0f, -CellSize),
            Direction.Up => new Vector3(0f, 0f, CellSize),
            _ => Vector3.zero
        };

        // Color the exit wall and disable its collider so the player can walk through it
        chosen.cellObj.SetExitWall(chosen.exitSide, exitWallMaterial, true);

        // Create an invisible trigger zone just outside the exit to trigger the win screen
        CreateWinTrigger(chosen.cellObj.transform.position + exitOffset);
    }

    private void CreateWinTrigger(Vector3 worldPos)
    {
        GameObject triggerObj = new GameObject("MazeExitTrigger");
        triggerObj.transform.position = worldPos + Vector3.up * 1f;
        triggerObj.transform.parent = transform;

        BoxCollider col = triggerObj.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(CellSize, 2f, CellSize);

        triggerObj.AddComponent<ExitWinTrigger>();
    }

}

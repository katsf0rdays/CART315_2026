using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class MazeRenderer : MonoBehaviour
{
    [SerializeField] MazeGenerator mazeGenerator;
    [SerializeField] GameObject MazeCellPrefab;
    public float CellSize = 1f;

    [Header("Player Spawning")]
    [SerializeField] Transform playerTransform; 
    [SerializeField] float playerSpawnHeight = 0f; // Prevents falling through the floor


    [Header("Orb Spawning")]
    [SerializeField] GameObject orbPrefab;
    [SerializeField] int numberOfOrbs = 10;
    [SerializeField] float orbHeight = 0.5f;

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
            }
        }

        Vector2Int centerCell = SpawnPlayerInCenter();
        SpawnOrbs();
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

}

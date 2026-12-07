using NUnit.Framework;
using Unity.VisualScripting;
using System.Collections.Generic;
using System.Collections; 
using UnityEngine;
using System.Security.Cryptography;

public class MazeGenerator : MonoBehaviour
{
    [UnityEngine.Range(5, 300)]
    public int mazeWidth, mazeHeight = 5;
    public int startX, startY;
    MazeCell[,] maze;
    Vector2Int currentCell;

    public MazeCell[,] GetMaze()
    {
        if (maze == null)
        {
            maze = new MazeCell[mazeWidth, mazeHeight];
            for (int x = 0; x < mazeWidth; x++)
            {
                for (int y = 0; y < mazeHeight; y++)
                {
                    maze[x, y] = new MazeCell(x, y);
                }
            }

            CarvePath(startX, startY);
        }

        return maze; 
    }

    List<Direction> directions = new List<Direction>
    {
        Direction.Up, Direction.Down, Direction.Left, Direction.Right

    };

    List <Direction> GetRandomDirections()
    {
        //Make a copy of our directions list that we can mess around with
        List<Direction> dir = new List<Direction>(directions);

        //Make a direction list to put our randomised directions into
        List<Direction> rndDir = new List<Direction>();

        while (dir.Count > 0)
        {
            int rnd = Random.Range(0, dir.Count);
            rndDir.Add(dir[rnd]);
            dir.RemoveAt(rnd);
        }

        return rndDir;
    }


    bool IsCellValid(int x, int y)
    {
        if (x < 0 || y < 0 || x > mazeWidth - 1 || y > mazeHeight - 1 || maze[x, y].visited)
            return false;
        else
            return true; 
    }


    Vector2Int CheckNeighbours()
    {
        List<Direction> rndDir = GetRandomDirections();


        for (int i = 0; i < rndDir.Count; i++)
        {
            Vector2Int neighbour = currentCell;

            switch (rndDir[i])
            {
                case Direction.Up:
                    neighbour.y++;
                    break;
                case Direction.Down:
                    neighbour.y--;
                    break;
                case Direction.Right:
                    neighbour.x++;
                    break;
                case Direction.Left:
                    neighbour.x--;
                    break;
            }

            if (IsCellValid(neighbour.x, neighbour.y))
                return neighbour;
        }

        return currentCell;
    }

    void BreakWalls (Vector2Int primaryCell, Vector2Int secondaryCell)
    {
        if (primaryCell.x > secondaryCell.x)
        {
            maze[primaryCell.x, primaryCell.y].leftWall = false;
        }
        else if (primaryCell.x < secondaryCell.x)
        {
            maze[secondaryCell.x, secondaryCell.y].leftWall = false;
        }
        else if (primaryCell.y < secondaryCell.y)
        {
            
            maze[primaryCell.x, primaryCell.y].topWall = false;
        }
        else if (primaryCell.y > secondaryCell.y)
        {
            
            maze[secondaryCell.x, secondaryCell.y].topWall = false;
        }
    }

    //Starting at the x, y passed in, carves a path through the maze until it encounters a "dead end"
    //(a dead end ia cell with no valid neighbours)
    void CarvePath(int x, int y)
    {
        //Perform a quick check to make sure our start position is within the boundaries of the map, 
        //if not, set them to a default (0) and throw a little warning up
        
        if(x < 0 || y < 0 || x > mazeWidth - 1 || y > mazeHeight - 1)
        {
            x = y = 0;
            Debug.LogWarning("Starting position is out of bounds, defaulting to 0, 0");
        }

        //Set current cell to the starting position we were passed
        currentCell = new Vector2Int(x, y);
        maze[currentCell.x, currentCell.y].visited = true;

        //List to keep track of our current path
        List<Vector2Int> path = new List<Vector2Int>();
        path.Add(currentCell);

        //Loop until we encounter a dead end
        bool deadEnd = false;
        while(!deadEnd)
        {
            //Get the next cell we are going to try
            Vector2Int nextCell = CheckNeighbours();

            //If that cell has no valid neighbours, set deadend to true so we break out of the loop
            if (nextCell == currentCell)
            {
                for (int i = path.Count - 1; i >= 0; i--)
                {
                    currentCell = path[i];
                    path.RemoveAt(i);
                    nextCell = CheckNeighbours();

                    //If we find a valid neighbour, break out of the loop
                    if (nextCell != currentCell)
                        break;
                }

                if (nextCell == currentCell)
                    deadEnd = true; 
            }
            else
            {
                BreakWalls(currentCell, nextCell);
                maze[currentCell.x, currentCell.y].visited = true;
                currentCell = nextCell;
                path.Add(currentCell); 
            }
        }

    }
}

public enum Direction
{
    Up,
    Down,
    Left,
    Right
}

public class MazeCell
{
    public bool visited;
    public int x, y;
    public bool topWall;
    public bool leftWall; 
    public Vector2Int position
    {
        get
        {
            return new Vector2Int(x, y);
        }
    }

    public MazeCell (int x, int y)
    {
        this.x = x;
        this.y = y;
        visited = false;
        topWall = leftWall = true; 
    }


}
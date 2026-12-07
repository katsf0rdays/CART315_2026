using UnityEngine;

public class MazeCellObject : MonoBehaviour
{
    [SerializeField] GameObject topWall;
    [SerializeField] GameObject bottomWall;
    [SerializeField] GameObject rightWall;
    [SerializeField] GameObject leftWall;

    public void Init (bool top, bool bottom, bool right, bool left)
    {
        topWall.SetActive(top);
        bottomWall.SetActive(bottom);
        rightWall.SetActive(right);
        leftWall.SetActive(left);
    }

    public void SetExitWall(Direction side, Material exitMaterial, bool passable)
    {
        GameObject targetWall = side switch
        {
            Direction.Up => topWall,
            Direction.Down => bottomWall,
            Direction.Right => rightWall,
            Direction.Left => leftWall,
            _ => null
        };

        if (targetWall == null) return;

        targetWall.SetActive(true);

        if (exitMaterial != null)
        {
            foreach (Renderer wallRenderer in targetWall.GetComponentsInChildren<Renderer>())
            {
                wallRenderer.material = exitMaterial;
            }
        }

        // Disable all colliders on that wall so the player can walk through
        foreach (Collider wallCollider in targetWall.GetComponentsInChildren<Collider>())
        {
            wallCollider.enabled = !passable;
        }
    }
}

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
            Renderer wallRenderer = targetWall.GetComponent<Renderer>();
            if (wallRenderer != null)
            {
                wallRenderer.material = exitMaterial;
            }
        }

        // Disables ONLY the parent wall's collider so the player can walk through while keeping the corner post solid
        Collider wallCollider = targetWall.GetComponent<Collider>();
        if (wallCollider != null)
        {
            wallCollider.enabled = !passable;
        }

        // Start playing the 3D proximity sound on the chosen exit wall
        AudioSource exitAudio = targetWall.GetComponentInChildren<AudioSource>();
        if (exitAudio != null && !exitAudio.isPlaying)
        {
            exitAudio.Play();
        }
    }
}

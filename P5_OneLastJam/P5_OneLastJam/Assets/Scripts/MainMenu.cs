using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Play()
    {
       SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Replay()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name == "CaughtMenu")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 2);
        }
        else if (currentScene.name == "EndMenu")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 3);
        }
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Player has quit the game."); 
    }
}

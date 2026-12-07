using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

//Copy pasted from previous project 
public class CounterUI : MonoBehaviour
{
    public TextMeshProUGUI counterText;
    public string prefix = "Orbs Collected: ";
    public int maxCount = 10;
    public bool showMaxInText = true; // Shows "0 / 10" if checked, or just "0" if unchecked

    [Header("Win Screen")]
    public bool unlockCursorOnWin = true;
    private int count = 0;
    private bool hasWon = false;
    private bool exitOpened = false;

    void Start()
    {
        UpdateDisplay();
    }

    public void AddToCounter(int amount = 1)
    {
        if (exitOpened) return;

        count = Mathf.Min(count + amount, maxCount);
        UpdateDisplay();

        if (count >= maxCount)
        {
            OpenMazeExit();
        }
    }

    public void ShowWinScreen()
    {
        if (hasWon) return;
        hasWon = true;

        if (unlockCursorOnWin)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 2);
    }

    private void UpdateDisplay()
    {
        if (counterText != null)
        {
            if (showMaxInText)
            {
                counterText.text = prefix + count + " / " + maxCount;
            }
            else
            {
                counterText.text = prefix + count;
            }
        }
    }

    private void OpenMazeExit()
    {
        exitOpened = true;

        // Find your renderer script and disable the exit wall
        MazeRenderer renderer = FindFirstObjectByType<MazeRenderer>();
        if (renderer != null)
        {
            renderer.OpenRandomExit();
        }

        // Optional: Update UI text so the player knows to look for the exit
        if (counterText != null)
        {
            counterText.text = "Exit Opened!";
        }
    }
}

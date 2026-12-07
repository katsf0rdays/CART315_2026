using UnityEngine;

public class ExitWinTrigger : MonoBehaviour
{

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!triggered && other.CompareTag("Player"))
        {
            triggered = true;
            CounterUI counter = FindFirstObjectByType<CounterUI>();
            if (counter != null)
            {
                counter.ShowWinScreen();
            }
        }
    }
}

using System.Collections;
using UnityEngine;

//Copy pasted from previous project
public class OrbPickup : MonoBehaviour
{
    [Header("Audio")]
    public AudioClip popSound;
    [Range(0f, 1f)]
    public float popVolume = 1f;

    [Header("Proximity Hum Fade-In")]
    public AudioSource humAudioSource;
    public float fadeInDuration = 2f;


    [Header("Enemy Difficulty Scaling")]
    public float speedBoostAmount = 0.15f;

    private bool isCollected = false;


    private void Awake()
    {
        // Automatically grab the AudioSource on the orb if not manually assigned
        if (humAudioSource == null)
        {
            humAudioSource = GetComponent<AudioSource>();
        }

        if (humAudioSource != null)
        {
            StartCoroutine(FadeInHum());
        }
    }

    private IEnumerator FadeInHum()
    {
        // Capture whatever volume you set in the Inspector as the target volume
        float targetVolume = humAudioSource.volume;
        humAudioSource.volume = 0f;

        if (!humAudioSource.isPlaying)
        {
            humAudioSource.Play();
        }

        float elapsed = 0f;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            humAudioSource.volume = Mathf.Lerp(0f, targetVolume, elapsed / fadeInDuration);
            yield return null;
        }

        humAudioSource.volume = targetVolume;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isCollected && other.CompareTag("Player"))
        {
            isCollected = true;

            if (popSound != null)
            {
                AudioSource.PlayClipAtPoint(popSound, transform.position, popVolume);
            }

            CounterUI counter = FindFirstObjectByType<CounterUI>();
            if (counter != null)
            {
                counter.AddToCounter(1);
            }

            EnemyChase enemy = FindFirstObjectByType<EnemyChase>();
            if (enemy != null)
            {
                enemy.IncreaseSpeed(speedBoostAmount);
            }

            Destroy(gameObject);
        }
    }
}

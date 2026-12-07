using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Shake Settings")]
    [Range(0f, 5f)]
    public float shakeMultiplier = 1f;
    private Vector3 originalLocalPos;
    private float currentShakeIntensity = 0f;


    [Header("Background Audio Settings")]
    [SerializeField] private AudioSource backgroundAudio;
    [Range(0f, 1f)]
    [SerializeField] private float normalVolume = 0.2f;
    [Range(0f, 1f)]
    [SerializeField] private float maxLookVolume = 0.8f;
    [SerializeField] private float volumeChangeSpeed = 5f;
    private void Awake()
    {
        Instance = this;
        originalLocalPos = transform.localPosition;
    }

    private void LateUpdate()
    {
        // Determine volume based on whether Shake() was called this frame
        float targetVolume = (currentShakeIntensity > 0f) ? maxLookVolume : normalVolume;

        if (backgroundAudio != null)
        {
            backgroundAudio.volume = Mathf.Lerp(backgroundAudio.volume, targetVolume, volumeChangeSpeed * Time.deltaTime);
        }

        if (currentShakeIntensity > 0f)
        {
            // Apply random jitter relative to the camera's resting local position
            Vector3 randomOffset = Random.insideUnitSphere * currentShakeIntensity;
            transform.localPosition = originalLocalPos + randomOffset;

            // Reset intensity each frame so continuous sight sustains it, and looking away stops it
            currentShakeIntensity = 0f;
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, originalLocalPos, 15f * Time.deltaTime);
        }
    }

    // Call this every frame while the cube is visible
    public void Shake(float intensity)
    {
        currentShakeIntensity = Mathf.Max(currentShakeIntensity, intensity);
    }
}

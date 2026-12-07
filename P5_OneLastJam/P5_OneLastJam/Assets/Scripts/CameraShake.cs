using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Shake Settings")]
    [Range(0f, 5f)]
    public float shakeMultiplier = 1f;
    private Vector3 originalLocalPos;
    private float currentShakeIntensity = 0f;

    private void Awake()
    {
        Instance = this;
        originalLocalPos = transform.localPosition;
    }

    private void LateUpdate()
    {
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

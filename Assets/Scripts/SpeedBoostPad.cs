using UnityEngine;

// Modification: a pad that gives the player a temporary speed boost.
public class SpeedBoostPad : MonoBehaviour
{
    public float speedMultiplier = 1.85f;
    public float boostDuration = 3.0f;
    public float forwardImpulse = 6.0f;
    public float padCooldown = 0.75f;

    private float lastTriggerTime = -100f;
    private float pulseTimer;
    private Vector3 baseScale;

    void Start()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {
        // Small scale pulse right after the pad is used.
        if (pulseTimer > 0f)
        {
            pulseTimer -= Time.deltaTime;
            float t = Mathf.Clamp01(pulseTimer / 0.3f);
            float scale = 1f + 0.25f * Mathf.Sin(t * Mathf.PI);
            transform.localScale = new Vector3(baseScale.x * scale, baseScale.y, baseScale.z * scale);
        }
        else
        {
            transform.localScale = baseScale;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (Time.time - lastTriggerTime < padCooldown) return;

        if (other.CompareTag("Player") && other.TryGetComponent(out PlayerController controller))
        {
            lastTriggerTime = Time.time;
            controller.ApplySpeedBoost(speedMultiplier, boostDuration, forwardImpulse);
            pulseTimer = 0.3f;
        }
    }
}

using UnityEngine;

public class CoinFlip : MonoBehaviour
{
    [Header("Flip Settings")]
    public float flipSpeed = 4f;   // Speed of coin flip

    [Header("Float Settings")]
    public float floatSpeed = 2f;  // How fast it bobs up and down
    public float floatHeight = 0.2f; // How high it floats

    [Header("Pulse Settings")]
    public float pulseSpeed = 3f;   // How fast it pulses
    public float pulseAmount = 0.05f; // How big the pulse is

    private float startY;
    private Vector3 baseScale;

    void Start() {
        startY = transform.position.y;
        baseScale = transform.localScale;
    }

    void Update() {
        // --- Flip Animation ---
        float scaleX = Mathf.Sin(Time.time * flipSpeed);
        if (Mathf.Approximately(scaleX, 0)) scaleX = 0.01f; // prevents vanishing
        transform.localScale = new Vector3(scaleX * baseScale.x, baseScale.y, baseScale.z);

        // --- Floating Animation ---
        float newY = startY + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        // --- Shine Pulse ---
        float pulse = 1 + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = new Vector3(transform.localScale.x * pulse, transform.localScale.y * pulse, transform.localScale.z);

    }
}

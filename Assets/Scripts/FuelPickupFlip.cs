using UnityEngine;

public class FuelPickupFlip : MonoBehaviour
{
    public float flipSpeed = 3f;
    private Vector3 baseScale;

    void Start() {
        baseScale = transform.localScale;
    }

    void Update() {
        float scaleX = Mathf.Sin(Time.time * flipSpeed);
        if (Mathf.Approximately(scaleX, 0)) scaleX = 0.01f; // prevents vanishing
        transform.localScale = new Vector3(scaleX * baseScale.x, baseScale.y, baseScale.z);

    }
}

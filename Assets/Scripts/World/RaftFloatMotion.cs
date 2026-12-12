using UnityEngine;

public class RaftFloatMotion : MonoBehaviour
{
    [SerializeField] float bobHeight = 0.22f;
    [SerializeField] float bobSpeed = 1.1f;
    [SerializeField] float rollAmount = 3f;
    [SerializeField] float pitchAmount = 4f;
    [SerializeField] float waveScale = 0.7f;
    Vector3 startPosition;
    Quaternion startRotation;

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void Update()
    {
        float t = Time.time * bobSpeed;
        float x = Mathf.Sin(t * 0.73f) * rollAmount;
        float z = Mathf.Cos(t * 0.91f) * pitchAmount;
        transform.position = startPosition + Vector3.up * (Mathf.Sin(t) * bobHeight * waveScale);
        transform.rotation = startRotation * Quaternion.Euler(z, 0f, x);
    }
}

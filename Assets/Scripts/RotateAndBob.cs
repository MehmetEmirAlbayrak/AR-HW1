using UnityEngine;

public class RotateAndBob : MonoBehaviour
{
    public float rotSpeed = 45, amp = 0.05f, freq = 2f; Vector3 p;
    void Start() { p = transform.localPosition; }
    void Update()
    {
        transform.Rotate(0, rotSpeed * Time.deltaTime, 0);
        transform.localPosition = p + Vector3.up * Mathf.Sin(Time.time * freq) * amp;
    }
}

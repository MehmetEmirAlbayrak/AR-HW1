using UnityEngine;

public class PingPongMove : MonoBehaviour
{
    public Vector3 dir = Vector3.right; public float dist = 0.1f, spd = 1f; Vector3 start;
    void Start() { start = transform.localPosition; }
    void Update() { transform.localPosition = start + dir * Mathf.Sin(Time.time * spd) * dist; }
}

using UnityEngine;

public class UiPingPong : MonoBehaviour
{
    public float dist = 30f, spd = 1.3f; RectTransform rt; Vector2 s;
    void Awake() { rt = GetComponent<RectTransform>(); s = rt.anchoredPosition; }
    void Update() { rt.anchoredPosition = s + Vector2.right * Mathf.Sin(Time.time * spd) * dist; }
}

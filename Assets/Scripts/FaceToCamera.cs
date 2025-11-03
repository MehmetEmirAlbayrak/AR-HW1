using UnityEngine;

public class FaceToCamera : MonoBehaviour
{
    void LateUpdate()
    {
        if (Camera.main)
            transform.LookAt(transform.position + Camera.main.transform.forward);
    }
}

using UnityEngine;

public class CameraFollowY : MonoBehaviour
{
    public Transform target;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 pos = transform.position;
        pos.y = target.position.y;
        transform.position = pos;
    }
}
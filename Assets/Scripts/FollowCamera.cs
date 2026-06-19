using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 8f;
    public float height = 4f;
    public float zoomSpeed = 5f;
    public float minDist = 3f;
    public float maxDist = 200f;
    public float rotateSmooth = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance = Mathf.Clamp(distance - scroll * zoomSpeed, minDist, maxDist);

        Vector3 desiredPos = target.position
            - target.forward * distance
            + Vector3.up * height;

        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * rotateSmooth);
        transform.LookAt(target.position + Vector3.up * 1.2f);
    }
}

using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 8, -10);

    [Header("縮放")]
    public float zoomSpeed = 2f;
    public float minZoom = 4f;
    public float maxZoom = 20f;

    private float currentZoom = 8f;

    void Start()
    {
        currentZoom = offset.magnitude;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 滾輪縮放
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        currentZoom = Mathf.Clamp(currentZoom - scroll * zoomSpeed * 10f, minZoom, maxZoom);

        Vector3 dir = offset.normalized;
        transform.position = target.position + dir * currentZoom;
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}

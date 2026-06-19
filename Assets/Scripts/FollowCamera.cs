using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 8f;
    public float height = 4f;
    public float zoomSpeed = 5f;
    public float minDist = 3f;
    public float maxDist = 200f;
    public float rotateSmooth = 15f; // 提高跟隨平滑度，使視角更靈敏

    public float mouseSensitivity = 2f;
    public float pitchMin = -25f; // 限制向下看的角度
    public float pitchMax = 70f;  // 限制向上看的角度

    private float pitch = 15f; // 初始偏好視角

    void Start()
    {
        // 游標控制狀態交由 GameManager 統一管理，此處不作強制設定
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 處理滾輪縮放距離
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance = Mathf.Clamp(distance - scroll * zoomSpeed, minDist, maxDist);

        // 僅在走路模式 (滑鼠被吸附) 時才讀取 Mouse Y 進行上下視角旋轉
        if (GameManager.isWalkingMode)
        {
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);
        }

        // 結合角色的 yaw (左右旋轉) 與相機的 pitch (上下旋轉)
        float targetYaw = target.eulerAngles.y;
        Quaternion cameraRotation = Quaternion.Euler(pitch, targetYaw, 0f);

        // 計算相機目標位置 (朝著玩家中心 Vector3.up * 1.2f 的後方延伸)
        Vector3 targetCenter = target.position + Vector3.up * 1.2f;
        Vector3 desiredPos = targetCenter - cameraRotation * Vector3.forward * distance;

        // 防穿模設計：獲取相機目標點的地面高度，並確保相機 y 軸不低於地面高度 + 1.2 單位
        float terrainY = 0f;
        if (TerrainGenerator.instance != null)
        {
            terrainY = TerrainGenerator.instance.GetHeight(desiredPos.x, desiredPos.z);
        }
        if (desiredPos.y < terrainY + 1.2f)
        {
            desiredPos.y = terrainY + 1.2f;
        }

        // 平滑插值移動相機位置
        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * rotateSmooth);
        
        // 讓相機朝向玩家中心
        transform.LookAt(targetCenter);
    }
}

using UnityEngine;

public class AutomaticDoor : MonoBehaviour
{
    public float closedAngleY;
    public float openAngleY;
    public float detectionRadius = 6f; // 偵測半徑，當玩家在此距離內時開門
    public float speed = 4f; // 開關門平滑速度

    private Transform player;

    public void Setup(float closedY, float openY)
    {
        closedAngleY = closedY;
        openAngleY = openY;
    }

    void Start()
    {
        // 尋找玩家物件
        GameObject playerGo = GameObject.Find("BlockPlayer");
        if (playerGo != null)
        {
            player = playerGo.transform;
        }
    }

    void Update()
    {
        if (player == null)
        {
            GameObject playerGo = GameObject.Find("BlockPlayer");
            if (playerGo != null) player = playerGo.transform;
            return;
        }

        // 計算門與玩家的水平距離 (忽略高度 Y 的影響更準確)
        Vector3 doorPos2D = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 playerPos2D = new Vector3(player.position.x, 0f, player.position.z);
        float distance = Vector3.Distance(doorPos2D, playerPos2D);

        // 如果玩家在範圍內則開門，否則關門
        float targetY = (distance <= detectionRadius) ? openAngleY : closedAngleY;

        // 平滑旋轉至目標角度
        float currentY = Mathf.LerpAngle(transform.localEulerAngles.y, targetY, Time.deltaTime * speed);
        transform.localRotation = Quaternion.Euler(0f, currentY, 0f);
    }
}

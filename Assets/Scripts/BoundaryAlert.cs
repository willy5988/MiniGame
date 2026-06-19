using UnityEngine;

public class BoundaryAlert : MonoBehaviour
{
    private float lastAlertTime = -10f;
    private const float alertCooldown = 3.0f; // 提示冷卻時間 (秒)，避免重複洗版

    void OnCollisionEnter(Collision collision)
    {
        CheckAndShowAlert(collision.gameObject);
    }

    void OnCollisionStay(Collision collision)
    {
        CheckAndShowAlert(collision.gameObject);
    }

    private void CheckAndShowAlert(GameObject go)
    {
        // 判定碰撞對象是否為玩家
        if (go.name == "BlockPlayer" || go.GetComponent<PlayerController>() != null)
        {
            if (Time.time - lastAlertTime > alertCooldown)
            {
                lastAlertTime = Time.time;
                string msg = "已抵達邊界！前方有看不見的屏障，請回頭探索農場。";
                Debug.Log("[BoundaryAlert] " + msg);
                if (GameManager.instance != null)
                {
                    GameManager.instance.ShowWarning(msg);
                }
            }
        }
    }
}

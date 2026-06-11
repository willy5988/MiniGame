using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int coins = 0;
    public Text coinText;
    public Text cropInfoText; // 顯示當前選擇的作物

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        // 動態顯示滑鼠下方農地的選擇作物
        if (cropInfoText != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 100f))
            {
                FarmPlot fp = hit.collider.GetComponent<FarmPlot>();
                if (fp != null && fp.state == FarmPlot.CropState.Empty
                    && fp.cropTypes != null && fp.cropTypes.Length > 0)
                {
                    cropInfoText.text = "[Z切換] " + fp.cropTypes[fp.selectedCrop].cropName
                        + "  +" + fp.cropTypes[fp.selectedCrop].coinReward + "金幣"
                        + "  " + fp.cropTypes[fp.selectedCrop].growTime + "秒";
                    return;
                }
            }
            cropInfoText.text = "";
        }
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (coinText != null)
            coinText.text = "Coins: " + coins;
    }
}

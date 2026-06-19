using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int coins = 100; // 初始金幣改為 100
    public Text coinText;
    public Text cropInfoText;
    public Text warningText;

    private float warningTimer = 0f;
    private const float warningDuration = 1.5f;

    void Awake() { instance = this; }

    void Start()
    {
        UpdateUI();
        if (warningText != null) warningText.text = "";
        if (cropInfoText != null) cropInfoText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (warningTimer > 0f)
        {
            warningTimer -= Time.deltaTime;
            if (warningTimer <= 0f && warningText != null)
                warningText.text = "";
        }
    }

    public void AddCoins(int amount) { coins += amount; UpdateUI(); }

    public bool CanAfford(int cost) { return coins >= cost; }

    public bool SpendCoins(int amount)
    {
        if (coins < amount) { ShowWarning("金幣不足！"); return false; }
        coins -= amount;
        UpdateUI();
        return true;
    }

    public void ShowWarning(string msg)
    {
        if (warningText != null) { warningText.text = msg; warningTimer = warningDuration; }
    }

    void UpdateUI()
    {
        if (coinText != null) coinText.text = "Coins: " + coins;
    }
}

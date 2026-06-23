using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<GameManager>();
                if (_instance == null)
                {
                    GameObject go = GameObject.Find("GameManager");
                    if (go != null) _instance = go.GetComponent<GameManager>();
                }
            }
            return _instance;
        }
    }

    public int coins = 100; // 初始金幣改為 100
    public Text coinText;
    public Text cropInfoText;
    public Text warningText;

    public static bool isWalkingMode = true; // 預設為走路模式
    public Text controlModeText;

    private float warningTimer = 0f;
    private const float warningDuration = 1.5f;

    void Awake() 
    { 
        _instance = this; 
        if (AchievementManager.instance == null)
        {
            GameObject achGo = new GameObject("AchievementManager");
            achGo.AddComponent<AchievementManager>();
        }
    }

    void Start()
    {
        UpdateUI();
        if (warningText != null) warningText.text = "";
        if (cropInfoText != null) cropInfoText.gameObject.SetActive(false);
        CreateControlModeUI();
    }

    void Update()
    {
        if (warningTimer > 0f)
        {
            warningTimer -= Time.deltaTime;
            if (warningTimer <= 0f && warningText != null)
                warningText.text = "";
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleControlMode();
        }
    }

    void CreateControlModeUI()
    {
        GameObject canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null) return;

        GameObject textGo = new GameObject("ControlModeText");
        textGo.transform.parent = canvasGo.transform;

        RectTransform rt = textGo.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0.8f); // 靠左上方偏上
        rt.anchorMax = new Vector2(0f, 0.8f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchoredPosition = new Vector2(20f, 0f); // 距邊緣 20 像素
        rt.sizeDelta = new Vector2(500f, 40f);

        controlModeText = textGo.AddComponent<Text>();
        controlModeText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        controlModeText.fontSize = 20;
        controlModeText.color = Color.yellow; // 黃色字體醒目
        controlModeText.alignment = TextAnchor.MiddleLeft;

        Shadow shadow = textGo.AddComponent<Shadow>();
        shadow.effectColor = Color.black;
        shadow.effectDistance = new Vector2(1.5f, -1.5f);

        UpdateControlModeUI();
    }

    public void ToggleControlMode()
    {
        isWalkingMode = !isWalkingMode;
        UpdateControlModeUI();
    }

    public void UpdateControlModeUI()
    {
        if (isWalkingMode)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (controlModeText != null)
            {
                controlModeText.text = "【走路模式】滑鼠旋轉視角 | 按 F 鍵切換為【種田模式】";
            }
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (controlModeText != null)
            {
                controlModeText.text = "【種田模式】滑鼠自由點擊 | 按 F 鍵切換為【走路模式】";
            }
        }
    }

    public void AddCoins(int amount) 
    { 
        coins += amount; 
        UpdateUI(); 
        if (AchievementManager.instance != null)
        {
            AchievementManager.instance.TrackProgress("coins_earned", amount);
        }
    }

    public bool CanAfford(int cost) { return coins >= cost; }

    public bool SpendCoins(int amount)
    {
        if (coins < amount) { ShowWarning("金幣不足！"); return false; }
        coins -= amount;
        UpdateUI();
        if (AchievementManager.instance != null)
        {
            AchievementManager.instance.TrackProgress("coins_spent", amount);
        }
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

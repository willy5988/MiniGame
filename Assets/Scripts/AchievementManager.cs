using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class AchievementManager : MonoBehaviour
{
    private static AchievementManager _instance;
    public static AchievementManager instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<AchievementManager>();
                if (_instance == null)
                {
                    GameObject go = GameObject.Find("AchievementManager");
                    if (go != null) _instance = go.GetComponent<AchievementManager>();
                }
            }
            return _instance;
        }
    }

    [System.Serializable]
    public class Achievement
    {
        public string id;
        public string title;
        public string description;
        public string icon; // e.g. "🌾", "🏆", "💰", "🐖", "🏠"
        public string statKey;
        public int targetValue;
        public int coinReward;

        public int progress
        {
            get { return PlayerPrefs.GetInt("Ach_Progress_" + id, 0); }
            set { PlayerPrefs.SetInt("Ach_Progress_" + id, value); }
        }

        public bool isUnlocked
        {
            get { return PlayerPrefs.GetInt("Ach_Unlocked_" + id, 0) == 1; }
            set { PlayerPrefs.SetInt("Ach_Unlocked_" + id, value ? 1 : 0); }
        }

        public bool isClaimed
        {
            get { return PlayerPrefs.GetInt("Ach_Claimed_" + id, 0) == 1; }
            set { PlayerPrefs.SetInt("Ach_Claimed_" + id, value ? 1 : 0); }
        }
    }

    public List<Achievement> achievements = new List<Achievement>();
    
    // UI References
    private GameObject panelGo;
    private GameObject buttonGo;
    private GameObject toastGo;
    private Text toastText;
    private float toastTimer = 0f;
    private int currentPage = 0;
    private List<GameObject> activeItemObjects = new List<GameObject>();
    private Text pageText;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void OnSceneLoaded()
    {
        if (_instance == null)
        {
            GameObject achGo = new GameObject("AchievementManager");
            _instance = achGo.AddComponent<AchievementManager>();
            DontDestroyOnLoad(achGo);
        }
    }

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        InitializeAchievements();
    }

    void Start()
    {
        CreateAchievementButton();
        CreateAchievementPanel();
        CreateToastUI();
    }

    void Update()
    {
        // Toggle panel with H key
        if (Input.GetKeyDown(KeyCode.H))
        {
            TogglePanel();
        }

        // Toast timer logic
        if (toastTimer > 0f)
        {
            toastTimer -= Time.deltaTime;
            if (toastTimer <= 0f && toastGo != null)
            {
                toastGo.SetActive(false);
            }
        }
    }

    void InitializeAchievements()
    {
        achievements.Clear();
        
        // 1. First Harvest
        achievements.Add(new Achievement {
            id = "first_harvest",
            title = "初試身手",
            description = "首次收割農作物",
            icon = "🌾",
            statKey = "crops_harvested",
            targetValue = 1,
            coinReward = 50
        });

        // 2. Green Thumb
        achievements.Add(new Achievement {
            id = "green_thumb",
            title = "綠色手指",
            description = "累計收割 15 次農作物",
            icon = "🥬",
            statKey = "crops_harvested",
            targetValue = 15,
            coinReward = 200
        });

        // 3. Farming Deity
        achievements.Add(new Achievement {
            id = "farming_deity",
            title = "神農氏降臨",
            description = "累計收割 50 次農作物",
            icon = "🚜",
            statKey = "crops_harvested",
            targetValue = 50,
            coinReward = 600
        });

        // 4. Animal Lover
        achievements.Add(new Achievement {
            id = "animal_lover",
            title = "小小牧場主",
            description = "累計購買 3 隻動物",
            icon = "🐥",
            statKey = "animals_bought",
            targetValue = 3,
            coinReward = 100
        });

        // 5. Animal Zoo
        achievements.Add(new Achievement {
            id = "animal_zoo",
            title = "野生動物園",
            description = "累計購買 10 隻動物",
            icon = "🐄",
            statKey = "animals_bought",
            targetValue = 10,
            coinReward = 400
        });

        // 6. Builder
        achievements.Add(new Achievement {
            id = "house_builder",
            title = "溫馨家園",
            description = "累計建造 3 棟房屋",
            icon = "🏠",
            statKey = "houses_built",
            targetValue = 3,
            coinReward = 300
        });

        // 7. Accumulating Wealth
        achievements.Add(new Achievement {
            id = "earn_bronze",
            title = "腰纏萬貫",
            description = "累計獲得 1000 金幣",
            icon = "🪙",
            statKey = "coins_earned",
            targetValue = 1000,
            coinReward = 200
        });

        // 8. Millionaire
        achievements.Add(new Achievement {
            id = "earn_gold",
            title = "百萬富翁",
            description = "累計獲得 5000 金幣",
            icon = "💰",
            statKey = "coins_earned",
            targetValue = 5000,
            coinReward = 1000
        });

        // 9. Time Traveler
        achievements.Add(new Achievement {
            id = "days_survived",
            title = "歲月靜好",
            description = "累計度過 3 天時間",
            icon = "📅",
            statKey = "days_passed",
            targetValue = 3,
            coinReward = 150
        });

        // 10. Nurturer
        achievements.Add(new Achievement {
            id = "animals_grown",
            title = "大發慈悲",
            description = "累計餵養動物長大 3 次",
            icon = "🍼",
            statKey = "animals_grown",
            targetValue = 3,
            coinReward = 150
        });

        // 11. Novice Angler
        achievements.Add(new Achievement {
            id = "fish_novice",
            title = "釣魚新手",
            description = "累計釣起 1 隻魚",
            icon = "🐟",
            statKey = "fish_caught",
            targetValue = 1,
            coinReward = 50
        });

        // 12. Master Angler
        achievements.Add(new Achievement {
            id = "fish_master",
            title = "釣魚大師",
            description = "累計釣起 10 隻魚",
            icon = "🦈",
            statKey = "fish_caught",
            targetValue = 10,
            coinReward = 200
        });

        // 13. Golden Legend
        achievements.Add(new Achievement {
            id = "golden_koi_legend",
            title = "黃金傳奇",
            description = "成功釣起極其稀有的黃金錦鯉",
            icon = "👑",
            statKey = "golden_koi_caught",
            targetValue = 1,
            coinReward = 500
        });

        // 14. SW Forest Explorer
        achievements.Add(new Achievement {
            id = "explore_forest",
            title = "樹影斑駁",
            description = "首次踏足西南方的溫帶松樹林區",
            icon = "🌲",
            statKey = "explore_forest",
            targetValue = 1,
            coinReward = 100
        });

        // 15. NW Snowy Mountain Explorer
        achievements.Add(new Achievement {
            id = "explore_mountain",
            title = "山登絕頂",
            description = "首次登上西北方的險峻岩石雪山",
            icon = "🏔️",
            statKey = "explore_mountain",
            targetValue = 1,
            coinReward = 150
        });

        // 16. SE Cactus Desert Explorer
        achievements.Add(new Achievement {
            id = "explore_desert",
            title = "沙海求生",
            description = "首次踏入東南方的金色仙人掌荒漠",
            icon = "🌵",
            statKey = "explore_desert",
            targetValue = 1,
            coinReward = 100
        });

        // 17. NE Volcanic Explorer
        achievements.Add(new Achievement {
            id = "explore_volcano",
            title = "浴火烈焰",
            description = "首次踏足東北方的火山熔岩焦土帶",
            icon = "🌋",
            statKey = "explore_volcano",
            targetValue = 1,
            coinReward = 200
        });
    }

    public void TrackProgress(string statKey, int amount = 1)
    {
        foreach (var ach in achievements)
        {
            if (ach.statKey == statKey)
            {
                ach.progress += amount;
                CheckUnlock(ach);
            }
        }
        
        if (panelGo != null && panelGo.activeSelf)
        {
            UpdateAchievementList();
        }
    }

    void CheckUnlock(Achievement ach)
    {
        if (!ach.isUnlocked && ach.progress >= ach.targetValue)
        {
            ach.isUnlocked = true;
            ShowUnlockToast(ach);
        }
    }

    public void ShowSystemNotification(string title, string desc)
    {
        #if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        try
        {
            // 清理特殊字元防止 PowerShell 命令出錯
            string escapedTitle = title.Replace("'", "''").Replace("\"", "\\\"");
            string escapedDesc = desc.Replace("'", "''").Replace("\"", "\\\"");

            string psCommand = $"-Command \"Add-Type -AssemblyName System.Windows.Forms; `$balloon = New-Object System.Windows.Forms.NotifyIcon; `$balloon.Icon = [System.Drawing.SystemIcons]::Information; `$balloon.BalloonTipIcon = [System.Windows.Forms.ToolTipIcon]::Info; `$balloon.BalloonTipTitle = '{escapedTitle}'; `$balloon.BalloonTipText = '{escapedDesc}'; `$balloon.Visible = `$true; `$balloon.ShowBalloonTip(5000); Start-Sleep -s 3; `$balloon.Dispose();\"";

            System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo();
            psi.FileName = "powershell.exe";
            psi.Arguments = psCommand;
            psi.CreateNoWindow = true;
            psi.UseShellExecute = false;

            System.Diagnostics.Process.Start(psi);
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Failed to show system notification: " + ex.Message);
        }
        #endif
    }

    void CreateToastUI()
    {
        GameObject canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null) return;

        toastGo = new GameObject("AchievementToast");
        toastGo.transform.parent = canvasGo.transform;
        
        RectTransform rt = toastGo.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f); // Top center
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -80f);
        rt.sizeDelta = new Vector2(380f, 75f);

        Image img = toastGo.AddComponent<Image>();
        img.color = new Color(0.08f, 0.08f, 0.1f, 0.95f);
        
        Shadow shadow = toastGo.AddComponent<Shadow>();
        shadow.effectColor = new Color(0.9f, 0.75f, 0.15f, 0.6f); // Golden outline shadow
        shadow.effectDistance = new Vector2(2f, -2f);

        GameObject textGo = new GameObject("Text");
        textGo.transform.parent = toastGo.transform;
        RectTransform txtRt = textGo.AddComponent<RectTransform>();
        txtRt.anchoredPosition = Vector3.zero;
        txtRt.sizeDelta = new Vector2(360f, 65f);

        toastText = textGo.AddComponent<Text>();
        toastText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        toastText.fontSize = 15;
        toastText.color = Color.white;
        toastText.alignment = TextAnchor.MiddleCenter;
        
        toastGo.SetActive(false);
    }

    public void ShowUnlockToast(Achievement ach)
    {
        if (toastGo == null || toastText == null) CreateToastUI();
        
        if (toastGo != null)
        {
            toastGo.SetActive(true);
            toastText.text = string.Format("🏆 <color=yellow><b>達成成就: {0}</b></color>!\n<size=12>{1}</size>\n<color=cyan><size=11>按 H 鍵或點擊左上角按鈕領取獎勵！</size></color>", ach.title, ach.description);
            toastTimer = 4.0f;
        }
    }

    void CreateAchievementButton()
    {
        GameObject canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null) return;

        buttonGo = new GameObject("Btn_Achievements");
        buttonGo.transform.parent = canvasGo.transform;

        RectTransform rt = buttonGo.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f); // Top Left
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(20f, -125f); // Below CoinText
        rt.sizeDelta = new Vector2(100f, 35f);

        Image img = buttonGo.AddComponent<Image>();
        img.color = new Color(0.15f, 0.15f, 0.18f, 0.85f);

        Button btn = buttonGo.AddComponent<Button>();
        btn.onClick.AddListener(TogglePanel);

        // Highlight shadow
        Shadow shadow = buttonGo.AddComponent<Shadow>();
        shadow.effectColor = new Color(0.9f, 0.75f, 0.15f, 0.4f);
        shadow.effectDistance = new Vector2(1f, -1f);

        GameObject textGo = new GameObject("Text");
        textGo.transform.parent = buttonGo.transform;
        RectTransform txtRt = textGo.AddComponent<RectTransform>();
        txtRt.anchoredPosition = Vector2.zero;
        txtRt.sizeDelta = new Vector2(100f, 35f);

        Text txt = textGo.AddComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize = 16;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.text = "🏆 成就 (H)";
    }

    void CreateAchievementPanel()
    {
        GameObject canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null) return;

        panelGo = new GameObject("AchievementPanel");
        panelGo.transform.parent = canvasGo.transform;

        RectTransform panelRt = panelGo.AddComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0.5f, 0.5f);
        panelRt.anchorMax = new Vector2(0.5f, 0.5f);
        panelRt.pivot = new Vector2(0.5f, 0.5f);
        panelRt.anchoredPosition = Vector2.zero;
        panelRt.sizeDelta = new Vector2(650f, 480f);

        Image panelImg = panelGo.AddComponent<Image>();
        panelImg.color = new Color(0.06f, 0.06f, 0.08f, 0.96f);

        Shadow border = panelGo.AddComponent<Shadow>();
        border.effectColor = new Color(0.9f, 0.75f, 0.15f, 0.8f); // Golden outline border
        border.effectDistance = new Vector2(2f, -2f);

        // Title
        GameObject titleGo = new GameObject("Title");
        titleGo.transform.parent = panelGo.transform;
        RectTransform titleRt = titleGo.AddComponent<RectTransform>();
        titleRt.anchorMin = new Vector2(0.5f, 1f);
        titleRt.anchorMax = new Vector2(0.5f, 1f);
        titleRt.pivot = new Vector2(0.5f, 1f);
        titleRt.anchoredPosition = new Vector2(0f, -15f);
        titleRt.sizeDelta = new Vector2(500f, 40f);

        Text titleTxt = titleGo.AddComponent<Text>();
        titleTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleTxt.fontSize = 24;
        titleTxt.color = new Color(1f, 0.85f, 0.2f);
        titleTxt.alignment = TextAnchor.MiddleCenter;
        titleTxt.text = "🏆 榮譽成就與獎勵系統";

        Shadow titleShadow = titleGo.AddComponent<Shadow>();
        titleShadow.effectColor = Color.black;
        titleShadow.effectDistance = new Vector2(2f, -2f);

        // Close Button
        GameObject closeGo = new GameObject("Btn_Close");
        closeGo.transform.parent = panelGo.transform;
        RectTransform closeRt = closeGo.AddComponent<RectTransform>();
        closeRt.anchorMin = new Vector2(1f, 1f);
        closeRt.anchorMax = new Vector2(1f, 1f);
        closeRt.pivot = new Vector2(1f, 1f);
        closeRt.anchoredPosition = new Vector2(-15f, -15f);
        closeRt.sizeDelta = new Vector2(35f, 35f);

        Image closeImg = closeGo.AddComponent<Image>();
        closeImg.color = new Color(0.6f, 0.1f, 0.1f, 0.8f);

        Button closeBtn = closeGo.AddComponent<Button>();
        closeBtn.onClick.AddListener(() => panelGo.SetActive(false));

        GameObject closeTextGo = new GameObject("Text");
        closeTextGo.transform.parent = closeGo.transform;
        RectTransform closeTxtRt = closeTextGo.AddComponent<RectTransform>();
        closeTxtRt.anchoredPosition = Vector2.zero;
        closeTxtRt.sizeDelta = new Vector2(35f, 35f);

        Text closeTxt = closeTextGo.AddComponent<Text>();
        closeTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        closeTxt.fontSize = 18;
        closeTxt.color = Color.white;
        closeTxt.alignment = TextAnchor.MiddleCenter;
        closeTxt.text = "X";

        // Navigation Buttons
        // Prev Page
        GameObject prevGo = new GameObject("Btn_Prev");
        prevGo.transform.parent = panelGo.transform;
        RectTransform prevRt = prevGo.AddComponent<RectTransform>();
        prevRt.anchorMin = new Vector2(0f, 0f);
        prevRt.anchorMax = new Vector2(0f, 0f);
        prevRt.pivot = new Vector2(0f, 0f);
        prevRt.anchoredPosition = new Vector2(40f, 15f);
        prevRt.sizeDelta = new Vector2(100f, 30f);

        Image prevImg = prevGo.AddComponent<Image>();
        prevImg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

        Button prevBtn = prevGo.AddComponent<Button>();
        prevBtn.onClick.AddListener(() => ChangePage(-1));

        GameObject prevTextGo = new GameObject("Text");
        prevTextGo.transform.parent = prevGo.transform;
        RectTransform prevTxtRt = prevTextGo.AddComponent<RectTransform>();
        prevTxtRt.anchoredPosition = Vector2.zero;
        prevTxtRt.sizeDelta = new Vector2(100f, 30f);

        Text prevTxt = prevTextGo.AddComponent<Text>();
        prevTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        prevTxt.fontSize = 16;
        prevTxt.color = Color.white;
        prevTxt.alignment = TextAnchor.MiddleCenter;
        prevTxt.text = "< 上一頁";

        // Next Page
        GameObject nextGo = new GameObject("Btn_Next");
        nextGo.transform.parent = panelGo.transform;
        RectTransform nextRt = nextGo.AddComponent<RectTransform>();
        nextRt.anchorMin = new Vector2(1f, 0f);
        nextRt.anchorMax = new Vector2(1f, 0f);
        nextRt.pivot = new Vector2(1f, 0f);
        nextRt.anchoredPosition = new Vector2(-40f, 15f);
        nextRt.sizeDelta = new Vector2(100f, 30f);

        Image nextImg = nextGo.AddComponent<Image>();
        nextImg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

        Button nextBtn = nextGo.AddComponent<Button>();
        nextBtn.onClick.AddListener(() => ChangePage(1));

        GameObject nextTextGo = new GameObject("Text");
        nextTextGo.transform.parent = nextGo.transform;
        RectTransform nextTxtRt = nextTextGo.AddComponent<RectTransform>();
        nextTxtRt.anchoredPosition = Vector2.zero;
        nextTxtRt.sizeDelta = new Vector2(100f, 30f);

        Text nextTxt = nextTextGo.AddComponent<Text>();
        nextTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        nextTxt.fontSize = 16;
        nextTxt.color = Color.white;
        nextTxt.alignment = TextAnchor.MiddleCenter;
        nextTxt.text = "下一頁 >";

        // Page text
        GameObject pageTextGo = new GameObject("PageText");
        pageTextGo.transform.parent = panelGo.transform;
        RectTransform pageTextRt = pageTextGo.AddComponent<RectTransform>();
        pageTextRt.anchorMin = new Vector2(0.5f, 0f);
        pageTextRt.anchorMax = new Vector2(0.5f, 0f);
        pageTextRt.pivot = new Vector2(0.5f, 0f);
        pageTextRt.anchoredPosition = new Vector2(0f, 15f);
        pageTextRt.sizeDelta = new Vector2(150f, 30f);

        pageText = pageTextGo.AddComponent<Text>();
        pageText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        pageText.fontSize = 16;
        pageText.color = Color.gray;
        pageText.alignment = TextAnchor.MiddleCenter;
        pageText.text = "第 1 / 2 頁";

        panelGo.SetActive(false);
    }

    public void TogglePanel()
    {
        if (panelGo == null) CreateAchievementPanel();
        
        bool nextState = !panelGo.activeSelf;
        panelGo.SetActive(nextState);
        
        if (nextState)
        {
            if (GameManager.isWalkingMode)
            {
                GameManager.instance.ToggleControlMode(); // Switch to cursor mode
            }
            currentPage = 0;
            UpdateAchievementList();
        }
        else
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.UpdateControlModeUI();
            }
        }
    }

    void ChangePage(int delta)
    {
        currentPage += delta;
        int maxPage = (achievements.Count - 1) / 5;
        if (currentPage < 0) currentPage = 0;
        if (currentPage > maxPage) currentPage = maxPage;
        
        UpdateAchievementList();
    }

    void UpdateAchievementList()
    {
        foreach (var go in activeItemObjects)
        {
            Destroy(go);
        }
        activeItemObjects.Clear();

        if (pageText != null)
        {
            int totalPages = (achievements.Count - 1) / 5 + 1;
            pageText.text = string.Format("第 {0} / {1} 頁", currentPage + 1, totalPages);
        }

        int startIdx = currentPage * 5;
        int endIdx = Mathf.Min(startIdx + 5, achievements.Count);

        float startY = 140f;
        float ySpacing = 72f;

        for (int i = startIdx; i < endIdx; i++)
        {
            int index = i;
            var ach = achievements[index];

            GameObject cardGo = new GameObject("Card_" + ach.id);
            cardGo.transform.parent = panelGo.transform;
            activeItemObjects.Add(cardGo);

            RectTransform cardRt = cardGo.AddComponent<RectTransform>();
            cardRt.anchorMin = new Vector2(0.5f, 0.5f);
            cardRt.anchorMax = new Vector2(0.5f, 0.5f);
            cardRt.pivot = new Vector2(0.5f, 0.5f);
            cardRt.anchoredPosition = new Vector2(0f, startY - (i - startIdx) * ySpacing);
            cardRt.sizeDelta = new Vector2(580f, 64f);

            Image cardImg = cardGo.AddComponent<Image>();
            if (ach.isClaimed)
            {
                cardImg.color = new Color(0.08f, 0.08f, 0.08f, 0.6f);
            }
            else if (ach.isUnlocked)
            {
                cardImg.color = new Color(0.12f, 0.22f, 0.15f, 0.9f); // Soft green for unlocked
            }
            else
            {
                cardImg.color = new Color(0.12f, 0.12f, 0.15f, 0.85f);
            }

            Shadow cardShadow = cardGo.AddComponent<Shadow>();
            cardShadow.effectColor = ach.isUnlocked && !ach.isClaimed ? new Color(0.9f, 0.75f, 0.15f, 0.4f) : new Color(0f, 0f, 0f, 0.3f);
            cardShadow.effectDistance = new Vector2(1f, -1f);

            // Icon Text
            GameObject iconGo = new GameObject("Icon");
            iconGo.transform.parent = cardGo.transform;
            RectTransform iconRt = iconGo.AddComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0f, 0.5f);
            iconRt.anchorMax = new Vector2(0f, 0.5f);
            iconRt.pivot = new Vector2(0f, 0.5f);
            iconRt.anchoredPosition = new Vector2(15f, 0f);
            iconRt.sizeDelta = new Vector2(50f, 50f);

            Text iconTxt = iconGo.AddComponent<Text>();
            iconTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            iconTxt.fontSize = 28;
            iconTxt.alignment = TextAnchor.MiddleCenter;
            iconTxt.text = ach.icon;

            // Info Panel
            GameObject infoGo = new GameObject("InfoPanel");
            infoGo.transform.parent = cardGo.transform;
            RectTransform infoRt = infoGo.AddComponent<RectTransform>();
            infoRt.anchorMin = new Vector2(0f, 0.5f);
            infoRt.anchorMax = new Vector2(0f, 0.5f);
            infoRt.pivot = new Vector2(0f, 0.5f);
            infoRt.anchoredPosition = new Vector2(75f, 0f);
            infoRt.sizeDelta = new Vector2(250f, 55f);

            // Title
            GameObject titleGo = new GameObject("Title");
            titleGo.transform.parent = infoGo.transform;
            RectTransform titleRt = titleGo.AddComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 1f);
            titleRt.anchorMax = new Vector2(0f, 1f);
            titleRt.pivot = new Vector2(0f, 1f);
            titleRt.anchoredPosition = new Vector2(0f, -5f);
            titleRt.sizeDelta = new Vector2(250f, 22f);

            Text titleTxt = titleGo.AddComponent<Text>();
            titleTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleTxt.fontSize = 17;
            titleTxt.fontStyle = FontStyle.Bold;
            titleTxt.color = ach.isUnlocked ? new Color(1f, 0.85f, 0.2f) : Color.white;
            titleTxt.alignment = TextAnchor.MiddleLeft;
            titleTxt.text = ach.title;

            // Description
            GameObject descGo = new GameObject("Description");
            descGo.transform.parent = infoGo.transform;
            RectTransform descRt = descGo.AddComponent<RectTransform>();
            descRt.anchorMin = new Vector2(0f, 0f);
            descRt.anchorMax = new Vector2(0f, 0f);
            descRt.pivot = new Vector2(0f, 0f);
            descRt.anchoredPosition = new Vector2(0f, 5f);
            descRt.sizeDelta = new Vector2(250f, 18f);

            Text descTxt = descGo.AddComponent<Text>();
            descTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            descTxt.fontSize = 12;
            descTxt.color = new Color(0.7f, 0.7f, 0.7f);
            descTxt.alignment = TextAnchor.MiddleLeft;
            descTxt.text = ach.description;

            // Progress text
            GameObject progGo = new GameObject("Progress");
            progGo.transform.parent = cardGo.transform;
            RectTransform progRt = progGo.AddComponent<RectTransform>();
            progRt.anchorMin = new Vector2(0f, 0.5f);
            progRt.anchorMax = new Vector2(0f, 0.5f);
            progRt.pivot = new Vector2(0f, 0.5f);
            progRt.anchoredPosition = new Vector2(340f, 0f);
            progRt.sizeDelta = new Vector2(130f, 50f);

            Text progTxt = progGo.AddComponent<Text>();
            progTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            progTxt.fontSize = 13;
            progTxt.alignment = TextAnchor.MiddleLeft;

            string progressStr = ach.isUnlocked ? "已達成!" : string.Format("進度: {0} / {1}", ach.progress, ach.targetValue);
            progTxt.text = string.Format("<color=white>{0}</color>\n<color=yellow>獎勵: 💰 +{1}</color>", progressStr, ach.coinReward);

            // Button
            GameObject actBtnGo = new GameObject("Btn_Action");
            actBtnGo.transform.parent = cardGo.transform;
            RectTransform actRt = actBtnGo.AddComponent<RectTransform>();
            actRt.anchorMin = new Vector2(1f, 0.5f);
            actRt.anchorMax = new Vector2(1f, 0.5f);
            actRt.pivot = new Vector2(1f, 0.5f);
            actRt.anchoredPosition = new Vector2(-15f, 0f);
            actRt.sizeDelta = new Vector2(90f, 35f);

            Image actImg = actBtnGo.AddComponent<Image>();
            Button btnComp = actBtnGo.AddComponent<Button>();

            GameObject btnTextGo = new GameObject("Text");
            btnTextGo.transform.parent = actBtnGo.transform;
            RectTransform btnTextRt = btnTextGo.AddComponent<RectTransform>();
            btnTextRt.anchoredPosition = Vector3.zero;
            btnTextRt.sizeDelta = new Vector2(90f, 35f);

            Text btnTxt = btnTextGo.AddComponent<Text>();
            btnTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            btnTxt.fontSize = 14;
            btnTxt.alignment = TextAnchor.MiddleCenter;

            if (ach.isClaimed)
            {
                actImg.color = new Color(0.15f, 0.15f, 0.15f, 0.8f);
                btnTxt.color = Color.gray;
                btnTxt.text = "已領取";
                btnComp.interactable = false;
            }
            else if (ach.isUnlocked)
            {
                actImg.color = new Color(0.85f, 0.65f, 0.1f, 1f);
                btnTxt.color = Color.white;
                btnTxt.text = "領取獎勵";
                btnComp.interactable = true;
                btnComp.onClick.AddListener(() => ClaimReward(index));
            }
            else
            {
                actImg.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);
                btnTxt.color = new Color(0.5f, 0.5f, 0.5f, 0.8f);
                btnTxt.text = "未達成";
                btnComp.interactable = false;
            }
        }
    }

    void ClaimReward(int index)
    {
        var ach = achievements[index];
        if (ach.isUnlocked && !ach.isClaimed)
        {
            ach.isClaimed = true;
            if (GameManager.instance != null)
            {
                GameManager.instance.AddCoins(ach.coinReward);
                GameManager.instance.ShowWarning(string.Format("領取成功！獲得金幣 +{0}！", ach.coinReward));
            }
            UpdateAchievementList();
        }
    }
}

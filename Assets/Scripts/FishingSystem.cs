using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FishingSystem : MonoBehaviour
{
    private static FishingSystem _instance;
    public static FishingSystem instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<FishingSystem>();
                if (_instance == null)
                {
                    GameObject go = GameObject.Find("FishingSystem");
                    if (go != null) _instance = go.GetComponent<FishingSystem>();
                }
            }
            return _instance;
        }
    }

    public enum FishingState { Idle, Casting, Waiting, Biting, Success, Missed }
    public FishingState currentState = FishingState.Idle;

    private GameObject playerGo;
    private Rigidbody playerRb;
    private Text fishingPromptText;
    private GameObject bobberGo;

    private float timer = 0f;
    private float biteWindow = 1.3f; // 1.3 seconds to react
    private float biteTime = 0f;
    private Vector3 castPosition;
    private string currentFishName = "";
    private int currentFishReward = 0;

    // Lake Settings
    private Vector3 lakeCenter = new Vector3(80f, 0f, 80f);
    private float lakeRadius = 35f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void OnSceneLoaded()
    {
        if (_instance == null)
        {
            GameObject go = new GameObject("FishingSystem");
            _instance = go.AddComponent<FishingSystem>();
            DontDestroyOnLoad(go);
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
    }

    void Start()
    {
        playerGo = GameObject.Find("BlockPlayer");
        if (playerGo != null)
        {
            playerRb = playerGo.GetComponent<Rigidbody>();
        }
        CreateFishingUI();
    }

    void Update()
    {
        if (playerGo == null)
        {
            playerGo = GameObject.Find("BlockPlayer");
            if (playerGo != null) playerRb = playerGo.GetComponent<Rigidbody>();
            return;
        }

        float distToLake = Vector3.Distance(new Vector3(playerGo.transform.position.x, 0f, playerGo.transform.position.z), new Vector3(lakeCenter.x, 0f, lakeCenter.z));
        bool nearLake = distToLake <= (lakeRadius + 4f); // Within 39 units

        // UI Prompt State Update
        UpdatePromptUI(nearLake);

        // Input Logic
        if (nearLake && Input.GetKeyDown(KeyCode.G))
        {
            OnPressFishingKey();
        }

        // Bobber micro-animation
        if (bobberGo != null)
        {
            if (currentState == FishingState.Waiting)
            {
                // Gentle bobbing in water
                float yOffset = Mathf.Sin(Time.time * 3f) * 0.04f;
                bobberGo.transform.position = new Vector3(castPosition.x, -0.6f + yOffset, castPosition.z);
            }
            else if (currentState == FishingState.Biting)
            {
                // Fast shaking and pulled down
                float shake = Mathf.Sin(Time.time * 30f) * 0.02f;
                bobberGo.transform.position = new Vector3(castPosition.x + shake, -1.0f, castPosition.z);
            }
        }
    }

    void CreateFishingUI()
    {
        GameObject canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null) return;

        GameObject textGo = new GameObject("FishingPromptText");
        textGo.transform.parent = canvasGo.transform;

        RectTransform rt = textGo.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f); // Bottom center
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 110f); // Directly above HotbarPanel
        rt.sizeDelta = new Vector2(600f, 40f);

        fishingPromptText = textGo.AddComponent<Text>();
        fishingPromptText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        fishingPromptText.fontSize = 20;
        fishingPromptText.color = Color.white;
        fishingPromptText.alignment = TextAnchor.MiddleCenter;

        Shadow shadow = textGo.AddComponent<Shadow>();
        shadow.effectColor = Color.black;
        shadow.effectDistance = new Vector2(1.5f, -1.5f);

        fishingPromptText.text = "";
    }

    void UpdatePromptUI(bool nearLake)
    {
        if (fishingPromptText == null) return;

        if (currentState == FishingState.Idle)
        {
            if (nearLake)
            {
                fishingPromptText.text = "<color=cyan>🌊 接近湖泊 | 按 [G] 鍵拋線釣魚</color>";
            }
            else
            {
                fishingPromptText.text = "";
            }
        }
    }

    void OnPressFishingKey()
    {
        if (currentState == FishingState.Idle)
        {
            StartCoroutine(CastingSequence());
        }
        else if (currentState == FishingState.Biting)
        {
            float reactTime = Time.time - biteTime;
            if (reactTime <= biteWindow)
            {
                StartCoroutine(SuccessSequence());
            }
        }
        else if (currentState == FishingState.Waiting || currentState == FishingState.Casting)
        {
            // Cancel fishing
            CancelFishing();
        }
    }

    IEnumerator CastingSequence()
    {
        currentState = FishingState.Casting;
        fishingPromptText.text = "<color=yellow>🎣 拋線中... 正在尋找魚兒...</color>";
        
        // Freeze Player
        if (playerRb != null) playerRb.isKinematic = true;

        // Calculate cast position (in front of player, into lake)
        Vector3 forward = playerGo.transform.forward;
        castPosition = playerGo.transform.position + forward * 6f;
        castPosition.y = -0.6f; // Water level height

        // Spawn Bobber visual
        bobberGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bobberGo.name = "FishingBobber";
        Destroy(bobberGo.GetComponent<Collider>());
        bobberGo.transform.position = castPosition;
        bobberGo.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);

        // Bobber Material (Bright Orange and White halves)
        Material bobberMat = new Material(Shader.Find("Standard"));
        bobberMat.color = new Color(1.0f, 0.35f, 0f); // Safety Orange
        bobberMat.SetFloat("_Glossiness", 0.3f);
        bobberGo.GetComponent<MeshRenderer>().sharedMaterial = bobberMat;

        yield return new WaitForSeconds(1.2f);

        if (currentState == FishingState.Casting)
        {
            StartCoroutine(WaitingSequence());
        }
    }

    IEnumerator WaitingSequence()
    {
        currentState = FishingState.Waiting;
        fishingPromptText.text = "<color=cyan>💬 等待魚兒咬鉤中... (按 G 鍵收線取消)</color>";

        // Wait a random duration before bite
        float waitTime = Random.Range(3.0f, 6.5f);
        yield return new WaitForSeconds(waitTime);

        if (currentState == FishingState.Waiting)
        {
            StartCoroutine(BiteSequence());
        }
    }

    IEnumerator BiteSequence()
    {
        currentState = FishingState.Biting;
        biteTime = Time.time;
        
        // Splash text and visual alert
        fishingPromptText.text = "<color=red><b>❗ 魚兒咬鉤了！快按 [G] 鍵收線！ ❗</b></color>";

        // Wait for bite window
        yield return new WaitForSeconds(biteWindow);

        if (currentState == FishingState.Biting)
        {
            StartCoroutine(MissedSequence());
        }
    }

    IEnumerator SuccessSequence()
    {
        currentState = FishingState.Success;
        
        // Roll fish loot
        RollLoot();

        fishingPromptText.text = string.Format("<color=yellow><b>🎉 成功收線！釣到了【{0}】！獲得金幣 +{1} 💰</b></color>", currentFishName, currentFishReward);
        
        // Add coins
        if (GameManager.instance != null)
        {
            GameManager.instance.AddCoins(currentFishReward);
        }

        // Track achievements
        if (AchievementManager.instance != null)
        {
            AchievementManager.instance.TrackProgress("fish_caught", 1);
            if (currentFishName == "黃金錦鯉")
            {
                AchievementManager.instance.TrackProgress("golden_koi_caught", 1);
            }
        }

        // Visual bobber cleanup
        if (bobberGo != null)
        {
            Destroy(bobberGo);
            bobberGo = null;
        }

        yield return new WaitForSeconds(2.5f);
        
        // Restore player
        if (playerRb != null) playerRb.isKinematic = false;
        currentState = FishingState.Idle;
    }

    IEnumerator MissedSequence()
    {
        currentState = FishingState.Missed;
        fishingPromptText.text = "<color=gray>❌ 哎呀... 魚兒吃完餌跑掉了...</color>";

        if (bobberGo != null)
        {
            Destroy(bobberGo);
            bobberGo = null;
        }

        yield return new WaitForSeconds(2.0f);

        // Restore player
        if (playerRb != null) playerRb.isKinematic = false;
        currentState = FishingState.Idle;
    }

    void CancelFishing()
    {
        currentState = FishingState.Idle;
        fishingPromptText.text = "<color=yellow>收線取消釣魚。</color>";
        
        if (bobberGo != null)
        {
            Destroy(bobberGo);
            bobberGo = null;
        }

        if (playerRb != null) playerRb.isKinematic = false;
    }

    void RollLoot()
    {
        float val = Random.value * 100f; // 0 to 100

        if (val < 40f) // 40%
        {
            currentFishName = "吳郭魚";
            currentFishReward = 15;
        }
        else if (val < 65f) // 25%
        {
            currentFishName = "鯽魚";
            currentFishReward = 25;
        }
        else if (val < 83f) // 18%
        {
            currentFishName = "大口黑鱸";
            currentFishReward = 50;
        }
        else if (val < 95f) // 12%
        {
            currentFishName = "野生鮭魚";
            currentFishReward = 85;
        }
        else if (val < 99f) // 4%
        {
            currentFishName = "大錦鯉";
            currentFishReward = 160;
        }
        else // 1%
        {
            currentFishName = "黃金錦鯉";
            currentFishReward = 380;
        }
    }
}

using UnityEngine;
using System.Collections;

public class Animal : MonoBehaviour
{
    public enum AnimalType { Cow, Sheep, Chicken, Pig, Dog, Cat, Horse, Duck }
    public AnimalType type;

    [System.Serializable]
    public class AnimalTypeInfo
    {
        public string animalName;
        public int cost;
        public int reward;
        public string yieldResourceName;
    }

    public static readonly AnimalTypeInfo[] DefaultAnimalInfos = new AnimalTypeInfo[]
    {
        new AnimalTypeInfo { animalName = "牛", cost = 150, reward = 40, yieldResourceName = "牛乳" },
        new AnimalTypeInfo { animalName = "羊", cost = 120, reward = 30, yieldResourceName = "羊毛" },
        new AnimalTypeInfo { animalName = "雞", cost = 60, reward = 15, yieldResourceName = "雞蛋" },
        new AnimalTypeInfo { animalName = "豬", cost = 100, reward = 25, yieldResourceName = "松露" },
        new AnimalTypeInfo { animalName = "狗", cost = 80, reward = 0, yieldResourceName = "跟隨/停留" },
        new AnimalTypeInfo { animalName = "貓", cost = 80, reward = 0, yieldResourceName = "撒嬌" },
        new AnimalTypeInfo { animalName = "馬", cost = 200, reward = 50, yieldResourceName = "皮革" },
        new AnimalTypeInfo { animalName = "鴨", cost = 50, reward = 12, yieldResourceName = "鴨蛋" }
    };

    public bool isBaby = true;
    public bool isFollowing = false;
    public float resourceCooldown = 0f;
    private const float MaxCooldown = 25f;

    private GameObject visualContainer;
    private Rigidbody rb;
    private BoxCollider bc;

    // 肢體動畫變數
    private Transform legFL, legFR, legBL, legBR, tail;
    private float wanderTimer = 0f;
    private Vector3 moveDirection = Vector3.zero;
    private float speed = 1.5f;

    void Awake()
    {
        rb = gameObject.AddComponent<Rigidbody>();
        rb.freezeRotation = true;
        
        bc = gameObject.AddComponent<BoxCollider>();
        // 依照不同動物給定初始碰撞大小
        bc.center = new Vector3(0f, 0.3f, 0f);
        bc.size = new Vector3(0.6f, 0.6f, 0.8f);

        visualContainer = new GameObject("Visuals");
        visualContainer.transform.parent = transform;
        visualContainer.transform.localPosition = Vector3.zero;
        visualContainer.transform.localRotation = Quaternion.identity;
    }

    void Start()
    {
        GenerateVisuals();
        
        // 尋找生成出來的肢體
        legFL = visualContainer.transform.Find("Leg_FL");
        legFR = visualContainer.transform.Find("Leg_FR");
        legBL = visualContainer.transform.Find("Leg_BL");
        legBR = visualContainer.transform.Find("Leg_BR");
        tail = visualContainer.transform.Find("Tail");

        // 如果是幼年，縮小尺寸
        UpdateScale();
    }

    public void Init(AnimalType animalType)
    {
        this.type = animalType;
    }

    void Update()
    {
        if (resourceCooldown > 0f)
        {
            resourceCooldown -= Time.deltaTime;
        }

        // 行為邏輯
        if (type == AnimalType.Dog && isFollowing)
        {
            FollowPlayerLogic();
        }
        else
        {
            WanderLogic();
        }

        // 擺動肢體動畫
        AnimateLimbs();
    }

    void FollowPlayerLogic()
    {
        GameObject player = GameObject.Find("BlockPlayer");
        if (player == null) return;

        Vector3 diff = player.transform.position - transform.position;
        diff.y = 0f; // 排除高度差
        float dist = diff.magnitude;

        if (dist > 2.5f)
        {
            moveDirection = diff.normalized;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDirection), Time.deltaTime * 8f);
            
            float activeSpeed = isBaby ? speed * 0.8f : speed * 1.2f;
            rb.velocity = new Vector3(moveDirection.x * activeSpeed, rb.velocity.y, moveDirection.z * activeSpeed);
        }
        else
        {
            rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
            moveDirection = Vector3.zero;
        }
    }

    void WanderLogic()
    {
        wanderTimer -= Time.deltaTime;
        if (wanderTimer <= 0f)
        {
            wanderTimer = Random.Range(3f, 7f);
            if (Random.value < 0.6f)
            {
                // 移動狀態
                float angle = Random.Range(0f, 360f);
                moveDirection = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                transform.rotation = Quaternion.LookRotation(moveDirection);
            }
            else
            {
                // 靜止狀態
                moveDirection = Vector3.zero;
                rb.velocity = new Vector3(0f, rb.velocity.y, 0f);
            }
        }

        if (moveDirection != Vector3.zero)
        {
            float activeSpeed = isBaby ? speed * 0.6f : speed;
            rb.velocity = new Vector3(moveDirection.x * activeSpeed, rb.velocity.y, moveDirection.z * activeSpeed);
        }
    }

    void AnimateLimbs()
    {
        // 只有在移動時才擺腿
        bool isMoving = rb.velocity.magnitude > 0.1f;
        if (isMoving)
        {
            float angle = Mathf.Sin(Time.time * (isBaby ? 14f : 10f)) * 30f;
            if (legFL != null) legFL.localRotation = Quaternion.Euler(angle, 0f, 0f);
            if (legFR != null) legFR.localRotation = Quaternion.Euler(-angle, 0f, 0f);
            if (legBL != null) legBL.localRotation = Quaternion.Euler(-angle, 0f, 0f);
            if (legBR != null) legBR.localRotation = Quaternion.Euler(angle, 0f, 0f);
            
            if (tail != null && type == AnimalType.Dog && isFollowing)
            {
                tail.localRotation = Quaternion.Euler(-60f, Mathf.Sin(Time.time * 20f) * 25f, 0f); // 尾巴歡樂擺動
            }
        }
        else
        {
            // 恢復原位
            if (legFL != null) legFL.localRotation = Quaternion.identity;
            if (legFR != null) legFR.localRotation = Quaternion.identity;
            if (legBL != null) legBL.localRotation = Quaternion.identity;
            if (legBR != null) legBR.localRotation = Quaternion.identity;
            if (tail != null) tail.localRotation = Quaternion.Euler(type == AnimalType.Dog ? -60f : (type == AnimalType.Cat ? 45f : 0f), 0f, 0f);
        }
    }

    public void Interact()
    {
        string animalName = DefaultAnimalInfos[(int)type].animalName;

        if (isBaby)
        {
            // 餵食長大
            if (GameManager.instance.SpendCoins(15))
            {
                isBaby = false;
                UpdateScale();
                GameManager.instance.ShowWarning(string.Format("餵食成功！你的小{0}長大成為成年{0}了！", animalName));
                StartCoroutine(JumpAnimation(3));
                
                if (AchievementManager.instance != null)
                {
                    AchievementManager.instance.TrackProgress("animals_grown", 1);
                }
            }
            else
            {
                GameManager.instance.ShowWarning("金幣不足 15 元，無法購買飼料餵食！");
            }
        }
        else
        {
            // 成年互動
            if (type == AnimalType.Dog)
            {
                isFollowing = !isFollowing;
                string stateStr = isFollowing ? "開始跟隨你！" : "停留在原地。";
                GameManager.instance.ShowWarning(animalName + stateStr);
                StartCoroutine(JumpAnimation(2));
            }
            else if (type == AnimalType.Cat)
            {
                GameManager.instance.ShowWarning(animalName + "舒服地喵喵叫，並對你撒嬌！");
                StartCoroutine(JumpAnimation(3));
            }
            else
            {
                // 生產資源
                if (resourceCooldown <= 0f)
                {
                    int reward = DefaultAnimalInfos[(int)type].reward;
                    string resName = DefaultAnimalInfos[(int)type].yieldResourceName;
                    
                    GameManager.instance.AddCoins(reward);
                    GameManager.instance.ShowWarning(string.Format("收成 {0}！獲得金幣 +{1}", resName, reward));
                    
                    resourceCooldown = MaxCooldown;
                    StartCoroutine(JumpAnimation(2));

                    if (AchievementManager.instance != null)
                    {
                        AchievementManager.instance.TrackProgress("animal_harvests", 1);
                    }
                }
                else
                {
                    GameManager.instance.ShowWarning(string.Format("{0} 還在休息中，需要再等 {1:0.0} 秒才能收成！", animalName, resourceCooldown));
                }
            }
        }
    }

    void UpdateScale()
    {
        if (isBaby)
        {
            transform.localScale = Vector3.one * 0.45f;
            bc.size = new Vector3(0.6f / 0.45f, 0.6f / 0.45f, 0.8f / 0.45f); // 調整碰撞盒與縮放比例相襯
        }
        else
        {
            transform.localScale = Vector3.one;
            bc.size = new Vector3(0.6f, 0.6f, 0.8f);
        }
    }

    IEnumerator JumpAnimation(int count)
    {
        for (int i = 0; i < count; i++)
        {
            float elapsed = 0f;
            float duration = 0.15f;
            Vector3 startPos = visualContainer.transform.localPosition;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float height = Mathf.Sin((elapsed / duration) * Mathf.PI) * 0.3f;
                visualContainer.transform.localPosition = new Vector3(startPos.x, startPos.y + height, startPos.z);
                yield return null;
            }
            visualContainer.transform.localPosition = startPos;
            yield return new WaitForSeconds(0.05f);
        }
    }

    void GenerateVisuals()
    {
        // 刪除舊的視覺
        foreach (Transform child in visualContainer.transform)
        {
            Destroy(child.gameObject);
        }

        switch (type)
        {
            case AnimalType.Cow:
                // 大身體
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.4f, 0f), Quaternion.identity, new Vector3(0.5f, 0.4f, 0.8f), Color.white, "Body");
                // 乳房
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.22f, -0.1f), Quaternion.identity, new Vector3(0.2f, 0.08f, 0.2f), new Color(1f, 0.75f, 0.8f), "Udder");
                // 乳牛黑斑
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0.26f, 0.45f, 0.1f), Quaternion.identity, new Vector3(0.02f, 0.2f, 0.3f), Color.black, "Spot");
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(-0.26f, 0.42f, -0.15f), Quaternion.identity, new Vector3(0.02f, 0.25f, 0.25f), Color.black, "Spot");
                // 頭部
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.65f, 0.45f), Quaternion.identity, new Vector3(0.35f, 0.35f, 0.35f), Color.white, "Head");
                // 鼻子
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.58f, 0.65f), Quaternion.identity, new Vector3(0.25f, 0.15f, 0.15f), new Color(1f, 0.75f, 0.8f), "Snout");
                // 牛角
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.15f, 0.85f, 0.45f), Quaternion.Euler(0f, 0f, -20f), new Vector3(0.04f, 0.1f, 0.04f), new Color(0.7f, 0.7f, 0.7f), "Horn");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.15f, 0.85f, 0.45f), Quaternion.Euler(0f, 0f, 20f), new Vector3(0.04f, 0.1f, 0.04f), new Color(0.7f, 0.7f, 0.7f), "Horn");
                // 4條腿
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.18f, 0.18f, 0.25f), Quaternion.identity, new Vector3(0.07f, 0.18f, 0.07f), Color.white, "Leg_FL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.18f, 0.18f, 0.25f), Quaternion.identity, new Vector3(0.07f, 0.18f, 0.07f), Color.white, "Leg_FR");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.18f, 0.18f, -0.25f), Quaternion.identity, new Vector3(0.07f, 0.18f, 0.07f), Color.white, "Leg_BL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.18f, 0.18f, -0.25f), Quaternion.identity, new Vector3(0.07f, 0.18f, 0.07f), Color.white, "Leg_BR");
                break;

            case AnimalType.Sheep:
                // 白蓬蓬羊毛身體
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.42f, 0f), Quaternion.identity, new Vector3(0.58f, 0.48f, 0.75f), Color.white, "Body");
                // 羊頭 (粉/皮膚色)
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.63f, 0.42f), Quaternion.identity, new Vector3(0.26f, 0.26f, 0.28f), new Color(1f, 0.88f, 0.8f), "Head");
                // 羊頭上羊毛帽
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.77f, 0.42f), Quaternion.identity, new Vector3(0.28f, 0.08f, 0.3f), Color.white, "WoolCap");
                // 4條腿
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.18f, 0.15f, 0.22f), Quaternion.identity, new Vector3(0.05f, 0.15f, 0.05f), new Color(1f, 0.88f, 0.8f), "Leg_FL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.18f, 0.15f, 0.22f), Quaternion.identity, new Vector3(0.05f, 0.15f, 0.05f), new Color(1f, 0.88f, 0.8f), "Leg_FR");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.18f, 0.15f, -0.22f), Quaternion.identity, new Vector3(0.05f, 0.15f, 0.05f), new Color(1f, 0.88f, 0.8f), "Leg_BL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.18f, 0.15f, -0.22f), Quaternion.identity, new Vector3(0.05f, 0.15f, 0.05f), new Color(1f, 0.88f, 0.8f), "Leg_BR");
                break;

            case AnimalType.Chicken:
                // 小雞身體
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.28f, 0f), Quaternion.identity, new Vector3(0.35f, 0.3f, 0.38f), Color.white, "Body");
                // 翅膀
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0.18f, 0.28f, 0f), Quaternion.identity, new Vector3(0.02f, 0.18f, 0.22f), Color.white, "Wing_R");
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(-0.18f, 0.28f, 0f), Quaternion.identity, new Vector3(0.02f, 0.18f, 0.22f), Color.white, "Wing_L");
                // 雞頭
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.52f, 0.15f), Quaternion.identity, new Vector3(0.18f, 0.22f, 0.18f), Color.white, "Head");
                // 雞嘴 (橘色)
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.5f, 0.26f), Quaternion.identity, new Vector3(0.08f, 0.08f, 0.08f), new Color(1f, 0.5f, 0f), "Beak");
                // 雞冠 (紅色)
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.65f, 0.13f), Quaternion.identity, new Vector3(0.03f, 0.08f, 0.12f), Color.red, "Comb");
                // 2條腿
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.08f, 0.1f, 0f), Quaternion.identity, new Vector3(0.03f, 0.1f, 0.03f), new Color(1f, 0.5f, 0f), "Leg_FL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.08f, 0.1f, 0f), Quaternion.identity, new Vector3(0.03f, 0.1f, 0.03f), new Color(1f, 0.5f, 0f), "Leg_FR");
                break;

            case AnimalType.Pig:
                // 粉色身體
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.35f, 0f), Quaternion.identity, new Vector3(0.48f, 0.4f, 0.75f), new Color(1f, 0.68f, 0.78f), "Body");
                // 豬頭
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.53f, 0.4f), Quaternion.identity, new Vector3(0.3f, 0.3f, 0.3f), new Color(1f, 0.68f, 0.78f), "Head");
                // 豬鼻子 (深粉紅)
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.46f, 0.56f), Quaternion.identity, new Vector3(0.18f, 0.12f, 0.12f), new Color(1f, 0.5f, 0.65f), "Snout");
                // 豬耳朵
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(-0.14f, 0.68f, 0.35f), Quaternion.Euler(0f, 0f, -20f), new Vector3(0.06f, 0.08f, 0.04f), new Color(1f, 0.58f, 0.7f), "Ear_L");
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0.14f, 0.68f, 0.35f), Quaternion.Euler(0f, 0f, 20f), new Vector3(0.06f, 0.08f, 0.04f), new Color(1f, 0.58f, 0.7f), "Ear_R");
                // 4條腿
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.16f, 0.15f, 0.22f), Quaternion.identity, new Vector3(0.05f, 0.15f, 0.05f), new Color(1f, 0.68f, 0.78f), "Leg_FL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.16f, 0.15f, 0.22f), Quaternion.identity, new Vector3(0.05f, 0.15f, 0.05f), new Color(1f, 0.68f, 0.78f), "Leg_FR");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.16f, 0.15f, -0.22f), Quaternion.identity, new Vector3(0.05f, 0.15f, 0.05f), new Color(1f, 0.68f, 0.78f), "Leg_BL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.16f, 0.15f, -0.22f), Quaternion.identity, new Vector3(0.05f, 0.15f, 0.05f), new Color(1f, 0.68f, 0.78f), "Leg_BR");
                break;

            case AnimalType.Dog:
                // 柴犬褐色身體
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.35f, 0f), Quaternion.identity, new Vector3(0.38f, 0.35f, 0.65f), new Color(0.72f, 0.53f, 0.3f), "Body");
                // 狗頭
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.6f, 0.35f), Quaternion.identity, new Vector3(0.28f, 0.28f, 0.28f), new Color(0.72f, 0.53f, 0.3f), "Head");
                // 鼻子與嘴巴
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.52f, 0.5f), Quaternion.identity, new Vector3(0.15f, 0.12f, 0.12f), new Color(0.3f, 0.2f, 0.1f), "Snout");
                // 耳朵
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(-0.12f, 0.76f, 0.3f), Quaternion.Euler(0f, 0f, 15f), new Vector3(0.06f, 0.1f, 0.05f), new Color(0.3f, 0.2f, 0.1f), "Ear_L");
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0.12f, 0.76f, 0.3f), Quaternion.Euler(0f, 0f, -15f), new Vector3(0.06f, 0.1f, 0.05f), new Color(0.3f, 0.2f, 0.1f), "Ear_R");
                // 4條腿
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.13f, 0.15f, 0.2f), Quaternion.identity, new Vector3(0.05f, 0.15f, 0.05f), new Color(0.72f, 0.53f, 0.3f), "Leg_FL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.13f, 0.15f, 0.2f), Quaternion.identity, new Vector3(0.05f, 0.15f, 0.05f), new Color(0.72f, 0.53f, 0.3f), "Leg_FR");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.13f, 0.15f, -0.2f), Quaternion.identity, new Vector3(0.05f, 0.15f, 0.05f), new Color(0.72f, 0.53f, 0.3f), "Leg_BL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.13f, 0.15f, -0.2f), Quaternion.identity, new Vector3(0.05f, 0.15f, 0.05f), new Color(0.72f, 0.53f, 0.3f), "Leg_BR");
                // 尾巴
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0f, 0.45f, -0.34f), Quaternion.Euler(-60f, 0f, 0f), new Vector3(0.04f, 0.15f, 0.04f), new Color(0.72f, 0.53f, 0.3f), "Tail");
                break;

            case AnimalType.Cat:
                // 橘貓身體
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.3f, 0f), Quaternion.identity, new Vector3(0.3f, 0.25f, 0.55f), new Color(1f, 0.6f, 0.15f), "Body");
                // 貓頭
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.5f, 0.28f), Quaternion.identity, new Vector3(0.24f, 0.22f, 0.24f), new Color(1f, 0.6f, 0.15f), "Head");
                // 嘴鼻 (白色)
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.44f, 0.4f), Quaternion.identity, new Vector3(0.08f, 0.08f, 0.05f), Color.white, "Snout");
                // 貓耳朵
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(-0.08f, 0.62f, 0.28f), Quaternion.Euler(0f, 0f, -15f), new Vector3(0.06f, 0.08f, 0.05f), new Color(1f, 0.6f, 0.15f), "Ear_L");
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0.08f, 0.62f, 0.28f), Quaternion.Euler(0f, 0f, 15f), new Vector3(0.06f, 0.08f, 0.05f), new Color(1f, 0.6f, 0.15f), "Ear_R");
                // 4條腿
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.1f, 0.12f, 0.18f), Quaternion.identity, new Vector3(0.04f, 0.12f, 0.04f), Color.white, "Leg_FL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.1f, 0.12f, 0.18f), Quaternion.identity, new Vector3(0.04f, 0.12f, 0.04f), Color.white, "Leg_FR");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.1f, 0.12f, -0.18f), Quaternion.identity, new Vector3(0.04f, 0.12f, 0.04f), new Color(1f, 0.6f, 0.15f), "Leg_BL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.1f, 0.12f, -0.18f), Quaternion.identity, new Vector3(0.04f, 0.12f, 0.04f), new Color(1f, 0.6f, 0.15f), "Leg_BR");
                // 貓尾巴
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0f, 0.38f, -0.28f), Quaternion.Euler(45f, 0f, 0f), new Vector3(0.03f, 0.2f, 0.03f), new Color(1f, 0.6f, 0.15f), "Tail");
                break;

            case AnimalType.Horse:
                // 褐色身體
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.45f, 0f), Quaternion.identity, new Vector3(0.45f, 0.45f, 0.9f), new Color(0.55f, 0.35f, 0.15f), "Body");
                // 脖子 (斜立)
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.75f, 0.38f), Quaternion.Euler(-25f, 0f, 0f), new Vector3(0.24f, 0.5f, 0.24f), new Color(0.55f, 0.35f, 0.15f), "Neck");
                // 頭部
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.95f, 0.52f), Quaternion.identity, new Vector3(0.22f, 0.22f, 0.38f), new Color(0.55f, 0.35f, 0.15f), "Head");
                // 黑色鬃毛
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.82f, 0.22f), Quaternion.identity, new Vector3(0.06f, 0.45f, 0.12f), Color.black, "Mane");
                // 黑色耳朵
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(-0.1f, 1.1f, 0.42f), Quaternion.Euler(15f, 0f, 10f), new Vector3(0.05f, 0.12f, 0.05f), Color.black, "Ear_L");
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0.1f, 1.1f, 0.42f), Quaternion.Euler(15f, 0f, -10f), new Vector3(0.05f, 0.12f, 0.05f), Color.black, "Ear_R");
                // 4條腿
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.16f, 0.2f, 0.28f), Quaternion.identity, new Vector3(0.06f, 0.2f, 0.06f), new Color(0.55f, 0.35f, 0.15f), "Leg_FL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.16f, 0.2f, 0.28f), Quaternion.identity, new Vector3(0.06f, 0.2f, 0.06f), new Color(0.55f, 0.35f, 0.15f), "Leg_FR");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.16f, 0.2f, -0.28f), Quaternion.identity, new Vector3(0.06f, 0.2f, 0.06f), new Color(0.55f, 0.35f, 0.15f), "Leg_BL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.16f, 0.2f, -0.28f), Quaternion.identity, new Vector3(0.06f, 0.2f, 0.06f), new Color(0.55f, 0.35f, 0.15f), "Leg_BR");
                // 尾巴 (黑色長條)
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0f, 0.42f, -0.48f), Quaternion.Euler(15f, 0f, 0f), new Vector3(0.04f, 0.25f, 0.04f), Color.black, "Tail");
                break;

            case AnimalType.Duck:
                // 黃色小鴨身體
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.28f, 0f), Quaternion.identity, new Vector3(0.35f, 0.28f, 0.45f), new Color(1f, 0.85f, 0.1f), "Body");
                // 翅膀
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0.18f, 0.28f, 0f), Quaternion.identity, new Vector3(0.02f, 0.16f, 0.25f), new Color(1f, 0.85f, 0.1f), "Wing_R");
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(-0.18f, 0.28f, 0f), Quaternion.identity, new Vector3(0.02f, 0.16f, 0.25f), new Color(1f, 0.85f, 0.1f), "Wing_L");
                // 頭部
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.48f, 0.16f), Quaternion.identity, new Vector3(0.2f, 0.2f, 0.2f), new Color(1f, 0.85f, 0.1f), "Head");
                // 扁扁橘色鴨嘴
                CreateAnimalPart(PrimitiveType.Cube, new Vector3(0f, 0.44f, 0.3f), Quaternion.identity, new Vector3(0.12f, 0.04f, 0.14f), new Color(1f, 0.5f, 0f), "Beak");
                // 2條橘色腿
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(-0.08f, 0.1f, 0.02f), Quaternion.identity, new Vector3(0.035f, 0.1f, 0.035f), new Color(1f, 0.5f, 0f), "Leg_FL");
                CreateAnimalPart(PrimitiveType.Cylinder, new Vector3(0.08f, 0.1f, 0.02f), Quaternion.identity, new Vector3(0.035f, 0.1f, 0.035f), new Color(1f, 0.5f, 0f), "Leg_FR");
                break;
        }
    }

    private void CreateAnimalPart(PrimitiveType type, Vector3 localPos, Quaternion localRot, Vector3 localScale, Color color, string name)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        Collider col = go.GetComponent<Collider>();
        if (col != null) Destroy(col);
        
        go.name = name;
        go.transform.parent = visualContainer.transform;
        go.transform.localPosition = localPos;
        go.transform.localRotation = localRot;
        go.transform.localScale = localScale;
        
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.SetFloat("_Glossiness", 0f);
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
    }
}

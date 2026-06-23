using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float runSpeedMultiplier = 1.8f;
    public float rotateSpeed = 200f;
    public float jumpForce = 6f;
    public Transform legL, legR;

    private Rigidbody rb;
    private bool jumpQueued = false;
    private int currentStyleIndex = 0;
    private float yaw = 0f;

    private Transform armL, armR, head, body;
    private float exploreCheckTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // 初始化肢體參考
        if (legL == null) legL = transform.Find("LegL");
        if (legR == null) legR = transform.Find("LegR");
        armL = transform.Find("ArmL");
        armR = transform.Find("ArmR");
        head = transform.Find("Head");
        body = transform.Find("Body");

        // 套用預設造型 (農夫)
        ApplyStyle(0);

        yaw = transform.eulerAngles.y;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
            jumpQueued = true;

        // 滑鼠水平旋轉 (Yaw)
        if (GameManager.isWalkingMode)
        {
            float mouseX = Input.GetAxis("Mouse X") * rotateSpeed * 0.008f;
            yaw += mouseX;
            rb.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
        else
        {
            // 在種田模式下，隨時同步 yaw 為當前的 transform.eulerAngles.y
            yaw = transform.eulerAngles.y;
        }

        // 按 C 鍵更換人物造型
        if (Input.GetKeyDown(KeyCode.C))
        {
            currentStyleIndex = (currentStyleIndex + 1) % 4;
            ApplyStyle(currentStyleIndex);
            if (GameManager.instance != null)
            {
                GameManager.instance.ShowWarning("造型已切換: " + GetStyleName(currentStyleIndex) + " (按 C 鍵切換)");
            }
        }

        // 腿部與手臂動畫
        if (legL != null && legR != null)
        {
            float xzSpeed = new Vector3(rb.velocity.x, 0, rb.velocity.z).magnitude;
            if (xzSpeed > 0.1f)
            {
                bool isMoving = GameManager.isWalkingMode 
                    ? (Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f || Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f)
                    : Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f;
                bool isRunning = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && isMoving;
                float swingSpeed = isRunning ? 18f : 10f;
                float swingAngle = isRunning ? 40f : 30f;
                float angle = Mathf.Sin(Time.time * swingSpeed) * swingAngle;
                
                legL.localRotation = Quaternion.Euler(angle, 0, 0);
                legR.localRotation = Quaternion.Euler(-angle, 0, 0);

                if (armL != null && armR != null)
                {
                    // 手臂擺動方向與同側腿相反，並稍微向外展以顯自然
                    armL.localRotation = Quaternion.Euler(-angle * 0.8f, 0, 10f);
                    armR.localRotation = Quaternion.Euler(angle * 0.8f, 0, -10f);
                }

                if (head != null) head.localPosition = new Vector3(0f, 1.65f, 0f);
                if (body != null) body.localPosition = new Vector3(0f, 1.0f, 0f);
            }
            else
            {
                legL.localRotation = Quaternion.identity;
                legR.localRotation = Quaternion.identity;

                // 站立時的呼吸 idle 動畫
                float idleWave = Mathf.Sin(Time.time * 2f);
                if (armL != null && armR != null)
                {
                    armL.localRotation = Quaternion.Euler(0f, 0f, 8f + idleWave * 2f);
                    armR.localRotation = Quaternion.Euler(0f, 0f, -8f - idleWave * 2f);
                }
                else
                {
                    if (armL != null) armL.localRotation = Quaternion.identity;
                    if (armR != null) armR.localRotation = Quaternion.identity;
                }

                if (head != null)
                {
                    head.localPosition = new Vector3(0f, 1.65f + idleWave * 0.015f, 0f);
                }
                if (body != null)
                {
                    body.localPosition = new Vector3(0f, 1.0f + idleWave * 0.008f, 0f);
                }
            }
        }

        // 每秒檢查一次地形探索成就
        exploreCheckTimer += Time.deltaTime;
        if (exploreCheckTimer >= 1.0f)
        {
            exploreCheckTimer = 0f;
            CheckTerrainAchievements();
        }
    }

    void CheckTerrainAchievements()
    {
        if (AchievementManager.instance == null) return;

        Vector3 pos = transform.position;
        float dist = Mathf.Sqrt(pos.x * pos.x + pos.z * pos.z);

        // 必須踏出中央平原 (半徑 150f 以外) 才算探索到新地形
        if (dist > 150f)
        {
            if (pos.x < 0f && pos.z < 0f)
            {
                if (PlayerPrefs.GetInt("Ach_Unlocked_explore_forest", 0) == 0)
                {
                    if (GameManager.instance != null) GameManager.instance.ShowWarning("🌲 進入生態系：西南茂密松樹林區！");
                    AchievementManager.instance.TrackProgress("explore_forest", 1);
                }
            }
            else if (pos.x < 0f && pos.z > 0f)
            {
                if (PlayerPrefs.GetInt("Ach_Unlocked_explore_mountain", 0) == 0)
                {
                    if (GameManager.instance != null) GameManager.instance.ShowWarning("🏔️ 進入生態系：西北險峻岩石雪山！");
                    AchievementManager.instance.TrackProgress("explore_mountain", 1);
                }
            }
            else if (pos.x > 0f && pos.z < 0f)
            {
                if (PlayerPrefs.GetInt("Ach_Unlocked_explore_desert", 0) == 0)
                {
                    if (GameManager.instance != null) GameManager.instance.ShowWarning("🌵 進入生態系：東南金色仙人掌荒漠！");
                    AchievementManager.instance.TrackProgress("explore_desert", 1);
                }
            }
            else if (pos.x > 0f && pos.z > 0f)
            {
                if (PlayerPrefs.GetInt("Ach_Unlocked_explore_volcano", 0) == 0)
                {
                    if (GameManager.instance != null) GameManager.instance.ShowWarning("🌋 進入生態系：東北火山熔岩焦土帶！");
                    AchievementManager.instance.TrackProgress("explore_volcano", 1);
                }
            }
        }
    }

    void FixedUpdate()
    {
        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");

        // 判斷是否在跑步 (按住 Shift 鍵且有在移動)
        bool isMoving = GameManager.isWalkingMode 
            ? (Mathf.Abs(v) > 0.1f || Mathf.Abs(h) > 0.1f)
            : Mathf.Abs(v) > 0.1f;
        
        bool isRunning = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && isMoving;
        float currentSpeed = isRunning ? moveSpeed * runSpeedMultiplier : moveSpeed;

        if (GameManager.isWalkingMode)
        {
            // 走路模式：A/D 鍵左右橫移 (Strafe)，不進行鍵盤旋轉 (由滑鼠控制旋轉)
            Vector3 move = (transform.forward * v + transform.right * h);
            if (move.magnitude > 1f) move.Normalize(); // 避免斜向移動變快
            move *= currentSpeed;
            rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
        }
        else
        {
            // 種田模式：A/D 鍵旋轉人物 (左右轉)，W/S 鍵前後移動
            Quaternion deltaRot = Quaternion.Euler(0, h * rotateSpeed * Time.fixedDeltaTime, 0);
            rb.MoveRotation(rb.rotation * deltaRot);

            Vector3 move = transform.forward * v * currentSpeed;
            rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
        }

        // 跳躍
        if (jumpQueued)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpQueued = false;
        }
    }

    bool IsGrounded()
    {
        // 修正：從 Y=0.5f 往下打，以防與地表初始重疊導致 SphereCast 被 Unity 忽略
        return Physics.SphereCast(
            transform.position + Vector3.up * 0.5f,
            0.2f,
            Vector3.down,
            out _,
            0.45f
        );
    }

    string GetStyleName(int index)
    {
        switch (index)
        {
            case 0: return "原野農夫";
            case 1: return "皇家騎士";
            case 2: return "可愛熊貓";
            case 3: return "神秘巫師";
            default: return "預設";
        }
    }

    void ApplyStyle(int index)
    {
        if (body == null) body = transform.Find("Body");
        if (head == null) head = transform.Find("Head");
        if (armL == null) armL = transform.Find("ArmL");
        if (armR == null) armR = transform.Find("ArmR");
        if (legL == null) legL = transform.Find("LegL");
        if (legR == null) legR = transform.Find("LegR");

        Transform eyeL = head != null ? head.Find("EyeL") : null;
        Transform eyeR = head != null ? head.Find("EyeR") : null;

        // 清除舊有的配件物件 (搜尋所有子物件，包括手腳與巢狀配件)
        var accessories = new System.Collections.Generic.List<GameObject>();
        foreach (Transform child in transform.GetComponentsInChildren<Transform>(true))
        {
            if (child != transform && child.name.StartsWith("Accessory_"))
            {
                accessories.Add(child.gameObject);
            }
        }
        foreach (var acc in accessories)
        {
            Destroy(acc);
        }

        // 輔助函式：安全設定顏色
        System.Action<Transform, Color> setCol = (t, c) =>
        {
            if (t == null) return;
            var r = t.GetComponent<Renderer>();
            if (r != null)
            {
                r.material.color = c;
                r.material.SetFloat("_Glossiness", 0f);
            }
        };

        // 輔助函式：創建配件並設定材質
        System.Func<string, PrimitiveType, Transform, Vector3, Vector3, Quaternion, Color, float, float, GameObject> createAcc = 
            (name, type, parent, pos, scale, rot, color, metallic, smoothness) =>
            {
                if (parent == null) return null;
                GameObject go = GameObject.CreatePrimitive(type);
                Destroy(go.GetComponent<Collider>());
                go.name = "Accessory_" + name;
                go.transform.parent = parent;
                go.transform.localPosition = pos;
                go.transform.localScale = scale;
                go.transform.localRotation = rot;
                
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = color;
                mat.SetFloat("_Metallic", metallic);
                mat.SetFloat("_Glossiness", smoothness);
                go.GetComponent<MeshRenderer>().sharedMaterial = mat;
                return go;
            };

        Color skinColor = new Color(1.0f, 0.82f, 0.7f);

        if (index == 0) // 原野農夫
        {
            setCol(head, skinColor);
            setCol(body, new Color(0.15f, 0.45f, 0.8f)); // 藍色上衣/吊帶褲
            setCol(armL, skinColor);
            setCol(armR, skinColor);
            setCol(legL, new Color(0.35f, 0.22f, 0.1f)); // 棕色靴子
            setCol(legR, new Color(0.35f, 0.22f, 0.1f));

            // 設定眼睛顏色 (深褐)
            setCol(eyeL, new Color(0.12f, 0.08f, 0.05f));
            setCol(eyeR, new Color(0.12f, 0.08f, 0.05f));

            // 草帽 (麥黃色)
            GameObject strawHat = createAcc("StrawHat", PrimitiveType.Cylinder, head, 
                new Vector3(0f, 0.52f, 0f), new Vector3(1.3f, 0.05f, 1.3f), Quaternion.identity, 
                new Color(0.9f, 0.8f, 0.35f), 0f, 0f);

            if (strawHat != null)
            {
                // 草帽紅色飾帶
                createAcc("HatRibbon", PrimitiveType.Cylinder, strawHat.transform, 
                    new Vector3(0f, 0.35f, 0f), new Vector3(1.02f, 0.4f, 1.02f), Quaternion.identity, 
                    new Color(0.8f, 0.15f, 0.15f), 0f, 0.2f);
            }

            // 雙頰粉紅腮紅
            createAcc("CheekL", PrimitiveType.Cube, head, 
                new Vector3(-0.25f, -0.1f, 0.49f), new Vector3(0.1f, 0.06f, 0.02f), Quaternion.identity, 
                new Color(1f, 0.6f, 0.6f), 0f, 0f);
            createAcc("CheekR", PrimitiveType.Cube, head, 
                new Vector3(0.25f, -0.1f, 0.49f), new Vector3(0.1f, 0.06f, 0.02f), Quaternion.identity, 
                new Color(1f, 0.6f, 0.6f), 0f, 0f);

            // 棕色頭髮 (側邊與後方)
            createAcc("HairL", PrimitiveType.Cube, head, 
                new Vector3(-0.48f, -0.1f, -0.1f), new Vector3(0.06f, 0.6f, 0.7f), Quaternion.identity, 
                new Color(0.35f, 0.22f, 0.1f), 0f, 0.1f);
            createAcc("HairR", PrimitiveType.Cube, head, 
                new Vector3(0.48f, -0.1f, -0.1f), new Vector3(0.06f, 0.6f, 0.7f), Quaternion.identity, 
                new Color(0.35f, 0.22f, 0.1f), 0f, 0.1f);
            createAcc("HairBack", PrimitiveType.Cube, head, 
                new Vector3(0f, -0.1f, -0.48f), new Vector3(0.9f, 0.6f, 0.06f), Quaternion.identity, 
                new Color(0.35f, 0.22f, 0.1f), 0f, 0.1f);

            // 吊帶褲肩帶 (深藍色)
            createAcc("StrapL", PrimitiveType.Cube, body, 
                new Vector3(-0.2f, 0.05f, 0.51f), new Vector3(0.12f, 0.9f, 0.02f), Quaternion.identity, 
                new Color(0.1f, 0.35f, 0.65f), 0f, 0.1f);
            createAcc("StrapR", PrimitiveType.Cube, body, 
                new Vector3(0.2f, 0.05f, 0.51f), new Vector3(0.12f, 0.9f, 0.02f), Quaternion.identity, 
                new Color(0.1f, 0.35f, 0.65f), 0f, 0.1f);

            // 吊帶褲金色鈕扣
            createAcc("ButtonL", PrimitiveType.Cube, body, 
                new Vector3(-0.2f, -0.25f, 0.52f), new Vector3(0.06f, 0.06f, 0.03f), Quaternion.identity, 
                new Color(0.95f, 0.8f, 0.2f), 0.5f, 0.5f);
            createAcc("ButtonR", PrimitiveType.Cube, body, 
                new Vector3(0.2f, -0.25f, 0.52f), new Vector3(0.06f, 0.06f, 0.03f), Quaternion.identity, 
                new Color(0.95f, 0.8f, 0.2f), 0.5f, 0.5f);

            // 皮革後背包 (深棕)
            GameObject backpack = createAcc("Backpack", PrimitiveType.Cube, body, 
                new Vector3(0f, 0.05f, -0.53f), new Vector3(0.7f, 0.6f, 0.25f), Quaternion.identity, 
                new Color(0.45f, 0.25f, 0.12f), 0.1f, 0.2f);
            if (backpack != null)
            {
                // 背包上方的睡袋 (綠色圓筒)
                createAcc("Bedroll", PrimitiveType.Cylinder, backpack.transform, 
                    new Vector3(0f, 0.55f, 0f), new Vector3(1.1f, 0.25f, 0.25f), Quaternion.Euler(0f, 90f, 0f), 
                    new Color(0.2f, 0.45f, 0.2f), 0f, 0.1f);
            }
        }
        else if (index == 1) // 皇家騎士
        {
            Color steelColor = new Color(0.6f, 0.62f, 0.65f);
            Color goldColor = new Color(0.9f, 0.75f, 0.15f);
            
            // 全身穿戴鋼鐵鎧甲 (設定為金屬材質)
            if (head != null) { setCol(head, steelColor); head.GetComponent<Renderer>().material.SetFloat("_Metallic", 0.8f); head.GetComponent<Renderer>().material.SetFloat("_Glossiness", 0.7f); }
            if (body != null) { setCol(body, steelColor); body.GetComponent<Renderer>().material.SetFloat("_Metallic", 0.8f); body.GetComponent<Renderer>().material.SetFloat("_Glossiness", 0.7f); }
            if (armL != null) { setCol(armL, steelColor); armL.GetComponent<Renderer>().material.SetFloat("_Metallic", 0.8f); armL.GetComponent<Renderer>().material.SetFloat("_Glossiness", 0.7f); }
            if (armR != null) { setCol(armR, steelColor); armR.GetComponent<Renderer>().material.SetFloat("_Metallic", 0.8f); armR.GetComponent<Renderer>().material.SetFloat("_Glossiness", 0.7f); }
            setCol(legL, new Color(0.35f, 0.35f, 0.38f)); // 暗鋼色
            setCol(legR, new Color(0.35f, 0.35f, 0.38f));

            // 設定眼睛為發光的青色 (看起來像頭盔裡露出的發光雙眼)
            setCol(eyeL, new Color(0.1f, 0.85f, 1.0f));
            setCol(eyeR, new Color(0.1f, 0.85f, 1.0f));
            if (eyeL != null) eyeL.GetComponent<Renderer>().material.SetColor("_EmissionColor", new Color(0.1f, 0.85f, 1.0f) * 1.5f);
            if (eyeR != null) eyeR.GetComponent<Renderer>().material.SetColor("_EmissionColor", new Color(0.1f, 0.85f, 1.0f) * 1.5f);

            // 頭盔護額/護目鏡 (暗鋼色橫向長條)
            createAcc("HelmetVisor", PrimitiveType.Cube, head, 
                new Vector3(0f, 0.05f, 0.48f), new Vector3(1.02f, 0.2f, 0.08f), Quaternion.identity, 
                new Color(0.15f, 0.15f, 0.18f), 0.9f, 0.6f);

            // 紅羽毛
            createAcc("Feather", PrimitiveType.Cube, head, 
                new Vector3(0f, 0.65f, -0.2f), new Vector3(0.08f, 0.35f, 0.15f), Quaternion.Euler(20f, 0f, 0f), 
                Color.red, 0f, 0.1f);

            // 肩甲 (圓潤鋼色)
            createAcc("PauldronL", PrimitiveType.Sphere, armL, 
                new Vector3(0f, 0.45f, 0f), new Vector3(1.4f, 0.35f, 1.4f), Quaternion.identity, 
                steelColor, 0.8f, 0.7f);
            createAcc("PauldronR", PrimitiveType.Sphere, armR, 
                new Vector3(0f, 0.45f, 0f), new Vector3(1.4f, 0.35f, 1.4f), Quaternion.identity, 
                steelColor, 0.8f, 0.7f);

            // 胸甲金色十字徽章
            createAcc("ChestCrossV", PrimitiveType.Cube, body, 
                new Vector3(0f, 0.1f, 0.51f), new Vector3(0.12f, 0.5f, 0.02f), Quaternion.identity, 
                goldColor, 0.8f, 0.8f);
            createAcc("ChestCrossH", PrimitiveType.Cube, body, 
                new Vector3(0f, 0.1f, 0.51f), new Vector3(0.4f, 0.12f, 0.02f), Quaternion.identity, 
                goldColor, 0.8f, 0.8f);

            // 後背藍金色皇家護盾
            GameObject shield = createAcc("Shield", PrimitiveType.Cube, body, 
                new Vector3(0f, 0f, -0.53f), new Vector3(0.7f, 0.9f, 0.06f), Quaternion.identity, 
                new Color(0.1f, 0.25f, 0.6f), 0.2f, 0.5f);
            if (shield != null)
            {
                // 盾牌上的金色裝飾十字
                createAcc("ShieldCrossV", PrimitiveType.Cube, shield.transform, 
                    new Vector3(0f, 0f, -0.51f), new Vector3(0.15f, 0.95f, 0.2f), Quaternion.identity, 
                    goldColor, 0.8f, 0.8f);
                createAcc("ShieldCrossH", PrimitiveType.Cube, shield.transform, 
                    new Vector3(0f, 0f, -0.51f), new Vector3(0.95f, 0.15f, 0.2f), Quaternion.identity, 
                    goldColor, 0.8f, 0.8f);
            }

            // 腰間佩劍 (劍鞘與金色護手劍柄)
            GameObject scabbard = createAcc("Scabbard", PrimitiveType.Cube, body, 
                new Vector3(-0.55f, -0.2f, 0.1f), new Vector3(0.12f, 0.7f, 0.12f), Quaternion.Euler(0f, 0f, -30f), 
                new Color(0.35f, 0.22f, 0.1f), 0f, 0.2f);
            if (scabbard != null)
            {
                // 劍柄護手
                GameObject hilt = createAcc("SwordHilt", PrimitiveType.Cube, scabbard.transform, 
                    new Vector3(0f, 0.45f, 0f), new Vector3(2.5f, 0.15f, 0.6f), Quaternion.identity, 
                    goldColor, 0.8f, 0.8f);
                // 劍柄把手 (紅色皮革纏繞)
                createAcc("SwordHandle", PrimitiveType.Cylinder, hilt.transform, 
                    new Vector3(0f, 1.2f, 0f), new Vector3(0.5f, 1.0f, 0.5f), Quaternion.identity, 
                    new Color(0.7f, 0.1f, 0.1f), 0f, 0.2f);
            }
        }
        else if (index == 2) // 可愛熊貓
        {
            setCol(head, Color.white);
            setCol(body, Color.white);
            setCol(armL, Color.black);
            setCol(armR, Color.black);
            setCol(legL, Color.black);
            setCol(legR, Color.black);

            // 眼睛設定為白色底
            setCol(eyeL, Color.white);
            setCol(eyeR, Color.white);

            // 熊貓黑眼圈
            createAcc("PandaEyePatchL", PrimitiveType.Cube, head, 
                new Vector3(-0.15f, 0.05f, 0.502f), new Vector3(0.22f, 0.22f, 0.02f), Quaternion.identity, 
                Color.black, 0f, 0.1f);
            createAcc("PandaEyePatchR", PrimitiveType.Cube, head, 
                new Vector3(0.15f, 0.05f, 0.502f), new Vector3(0.22f, 0.22f, 0.02f), Quaternion.identity, 
                Color.black, 0f, 0.1f);

            // 黑眼珠
            createAcc("PandaPupilL", PrimitiveType.Cube, head, 
                new Vector3(-0.15f, 0.05f, 0.515f), new Vector3(0.06f, 0.06f, 0.02f), Quaternion.identity, 
                Color.black, 0f, 0.1f);
            createAcc("PandaPupilR", PrimitiveType.Cube, head, 
                new Vector3(0.15f, 0.05f, 0.515f), new Vector3(0.06f, 0.06f, 0.02f), Quaternion.identity, 
                Color.black, 0f, 0.1f);

            // 雙頰粉紅腮紅
            createAcc("PandaCheekL", PrimitiveType.Cube, head, 
                new Vector3(-0.28f, -0.15f, 0.503f), new Vector3(0.08f, 0.05f, 0.02f), Quaternion.identity, 
                new Color(1f, 0.65f, 0.7f), 0f, 0.0f);
            createAcc("PandaCheekR", PrimitiveType.Cube, head, 
                new Vector3(0.28f, -0.15f, 0.503f), new Vector3(0.08f, 0.05f, 0.02f), Quaternion.identity, 
                new Color(1f, 0.65f, 0.7f), 0f, 0.0f);

            // 熊貓鼻子與嘴部區域
            GameObject snout = createAcc("Snout", PrimitiveType.Cube, head, 
                new Vector3(0f, -0.1f, 0.51f), new Vector3(0.18f, 0.12f, 0.08f), Quaternion.identity, 
                Color.white, 0f, 0.1f);
            if (snout != null)
            {
                // 小黑鼻頭
                createAcc("NoseTip", PrimitiveType.Cube, snout.transform, 
                    new Vector3(0f, 0.25f, 0.52f), new Vector3(0.5f, 0.3f, 0.2f), Quaternion.identity, 
                    Color.black, 0f, 0.1f);
            }

            // 熊貓耳朵
            createAcc("EarL", PrimitiveType.Cube, head, 
                new Vector3(-0.35f, 0.45f, 0f), new Vector3(0.2f, 0.2f, 0.2f), Quaternion.identity, 
                Color.black, 0f, 0.1f);
            createAcc("EarR", PrimitiveType.Cube, head, 
                new Vector3(0.35f, 0.45f, 0f), new Vector3(0.2f, 0.2f, 0.2f), Quaternion.identity, 
                Color.black, 0f, 0.1f);

            // 熊貓的白肚子圓滾滾補丁
            createAcc("Belly", PrimitiveType.Cube, body, 
                new Vector3(0f, -0.05f, 0.502f), new Vector3(0.7f, 0.65f, 0.02f), Quaternion.identity, 
                Color.white, 0f, 0.1f);

            // 右手握持的翠綠竹子 (武器/飾品)
            GameObject bamboo = createAcc("Bamboo", PrimitiveType.Cylinder, armR, 
                new Vector3(0f, -0.4f, 0.3f), new Vector3(0.35f, 2.2f, 0.35f), Quaternion.identity, 
                new Color(0.2f, 0.75f, 0.2f), 0.1f, 0.4f);
            if (bamboo != null)
            {
                // 竹葉1
                createAcc("BambooLeaf1", PrimitiveType.Cube, bamboo.transform, 
                    new Vector3(0.4f, 0.2f, 0f), new Vector3(0.8f, 0.2f, 0.2f), Quaternion.Euler(0f, 0f, -45f), 
                    new Color(0.3f, 0.85f, 0.25f), 0f, 0.1f);
                // 竹葉2
                createAcc("BambooLeaf2", PrimitiveType.Cube, bamboo.transform, 
                    new Vector3(-0.4f, 0.6f, 0f), new Vector3(0.8f, 0.2f, 0.2f), Quaternion.Euler(0f, 0f, 45f), 
                    new Color(0.3f, 0.85f, 0.25f), 0f, 0.1f);
            }
        }
        else if (index == 3) // 神秘巫師
        {
            Color purple = new Color(0.35f, 0.15f, 0.6f);
            Color goldColor = new Color(0.95f, 0.8f, 0.15f);
            
            setCol(head, skinColor);
            setCol(body, purple); // 法袍
            setCol(armL, purple);
            setCol(armR, purple);
            setCol(legL, new Color(0.2f, 0.1f, 0.35f));
            setCol(legR, new Color(0.2f, 0.1f, 0.35f));

            // 設定發出奧術光芒的眼睛 (紫色發光)
            setCol(eyeL, new Color(0.85f, 0.2f, 1.0f));
            setCol(eyeR, new Color(0.85f, 0.2f, 1.0f));
            if (eyeL != null) eyeL.GetComponent<Renderer>().material.SetColor("_EmissionColor", new Color(0.85f, 0.2f, 1.0f) * 1.5f);
            if (eyeR != null) eyeR.GetComponent<Renderer>().material.SetColor("_EmissionColor", new Color(0.85f, 0.2f, 1.0f) * 1.5f);

            // 長白鬍鬚 (大鬍子)
            createAcc("Beard", PrimitiveType.Cube, head, 
                new Vector3(0f, -0.4f, 0.32f), new Vector3(0.32f, 0.65f, 0.22f), Quaternion.Euler(12f, 0f, 0f), 
                new Color(0.95f, 0.95f, 0.95f), 0f, 0.05f);
            // 嘴上翹鬍子
            createAcc("Mustache", PrimitiveType.Cube, head, 
                new Vector3(0f, -0.15f, 0.49f), new Vector3(0.35f, 0.1f, 0.1f), Quaternion.identity, 
                new Color(0.95f, 0.95f, 0.95f), 0f, 0.05f);

            // 法袍胸前的黃金蕾絲飾邊
            createAcc("RobeTrim", PrimitiveType.Cube, body, 
                new Vector3(0f, 0.05f, 0.505f), new Vector3(0.12f, 0.9f, 0.02f), Quaternion.identity, 
                goldColor, 0.5f, 0.5f);

            // 巫師帽 (紫紅色)
            // 帽檐 (Cylinder)
            GameObject brim = createAcc("WitchBrim", PrimitiveType.Cylinder, head, 
                new Vector3(0f, 0.52f, 0f), new Vector3(1.3f, 0.02f, 1.3f), Quaternion.identity, 
                purple, 0f, 0.2f);

            if (brim != null)
            {
                // 金色帽帶
                createAcc("HatBand", PrimitiveType.Cylinder, head, 
                    new Vector3(0f, 0.58f, 0f), new Vector3(0.72f, 0.06f, 0.72f), Quaternion.identity, 
                    goldColor, 0.5f, 0.5f);
                // 銀色帽扣
                createAcc("HatBuckle", PrimitiveType.Cube, head, 
                    new Vector3(0f, 0.6f, 0.36f), new Vector3(0.12f, 0.08f, 0.03f), Quaternion.identity, 
                    new Color(0.85f, 0.9f, 0.95f), 0.8f, 0.8f);
            }

            // 帽頂 (Cone-like Cylinder stack)
            createAcc("WitchCone", PrimitiveType.Cylinder, head, 
                new Vector3(0f, 0.75f, 0f), new Vector3(0.7f, 0.25f, 0.7f), Quaternion.identity, 
                purple, 0f, 0.2f);

            createAcc("WitchTip", PrimitiveType.Cylinder, head, 
                new Vector3(0f, 1.05f, -0.05f), new Vector3(0.3f, 0.2f, 0.3f), Quaternion.Euler(15f, 0f, 0f), 
                purple, 0f, 0.2f);

            // 右手握持的奧術魔法權杖
            GameObject staff = createAcc("Staff", PrimitiveType.Cylinder, armR, 
                new Vector3(0f, -0.5f, 0.35f), new Vector3(0.4f, 2.6f, 0.4f), Quaternion.identity, 
                new Color(0.3f, 0.15f, 0.1f), 0f, 0.3f);
            if (staff != null)
            {
                // 權杖頂端發光的奧術水晶球 (球體)
                GameObject orb = createAcc("StaffOrb", PrimitiveType.Sphere, staff.transform, 
                    new Vector3(0f, 1.15f, 0f), new Vector3(1.6f, 0.25f, 1.6f), Quaternion.identity, 
                    new Color(0.85f, 0.2f, 1.0f), 0f, 1.0f);
                if (orb != null)
                {
                    // 讓水晶球材質自發光
                    orb.GetComponent<Renderer>().material.SetColor("_EmissionColor", new Color(0.85f, 0.2f, 1.0f) * 2.0f);
                    orb.GetComponent<Renderer>().material.EnableKeyword("_EMISSION");
                }
            }
        }
    }
}

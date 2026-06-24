using UnityEngine;
using UnityEngine.UI;

public class GridBuilder : MonoBehaviour
{
    public int selectedSlot = 0;
    public int seedCost = 10;
    public int selectedCropIndex = 0;
    public int selectedAnimalIndex = 0;
    public int selectedHouseIndex = 0;
    public float fenceRotationAngle = 0f;

    [System.Serializable]
    public class HouseTypeInfo
    {
        public string name;
        public int cost;
        public float width;
        public float height;
        public float depth;
    }

    public static readonly HouseTypeInfo[] DefaultHouseTypes = new HouseTypeInfo[]
    {
        new HouseTypeInfo { name = "小木屋", cost = 200, width = 4f, height = 3f, depth = 4f },
        new HouseTypeInfo { name = "現代別墅", cost = 350, width = 4f, height = 4.5f, depth = 4f },
        new HouseTypeInfo { name = "紅頂穀倉", cost = 280, width = 4f, height = 3.8f, depth = 4f }
    };

    private Camera cam;
    private GameObject preview;
    private GameObject previewPlot;
    private GameObject previewHouse;
    private GameObject previewFence;
    private Material previewMat;

    private GameObject hotbarPanel;
    private Image[] slotBackgrounds;
    private Text[] slotTexts;

    // 工具系統變數
    private Transform armR;
    private GameObject hoeTool;
    private GameObject wateringCanTool;
    private GameObject shovelTool;
    private bool isSwinging = false;
    private float swingTimer = 0f;
    private const float swingDuration = 0.25f;

    void Start()
    {
        // 延遲一幀確保 Camera.main 已初始化
        cam = null;
        CreatePreview();
        SetupTools();
        CreateHotbarUI();
        
        if (PlayerPrefs.HasKey("MiniGame_SaveFile"))
        {
            LoadGame();
        }
        else
        {
            GenerateDefaultGreenhousePlots(); // 新增：預先生成溫室內 4x4 農田與石板走道
        }
    }

    void SetupTools()
    {
        GameObject playerObj = GameObject.Find("BlockPlayer");
        if (playerObj != null)
        {
            armR = playerObj.transform.Find("ArmR");
            if (armR != null)
            {
                // 先清除可能舊的工具（重新開始時防呆）
                foreach (Transform t in armR)
                {
                    if (t.name.StartsWith("Tool_"))
                    {
                        Destroy(t.gameObject);
                    }
                }

                CreateHoe();
                CreateWateringCan();
                CreateShovel();
                UpdateToolVisibility();
            }
        }
    }

    void CreateHoe()
    {
        hoeTool = new GameObject("Tool_Hoe");
        hoeTool.transform.parent = armR;
        hoeTool.transform.localPosition = Vector3.zero;
        hoeTool.transform.localRotation = Quaternion.identity;

        // 柄 (Handle)
        GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(handle.GetComponent<Collider>());
        handle.transform.parent = hoeTool.transform;
        handle.transform.localPosition = new Vector3(0f, -0.3f, 0.2f);
        handle.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        handle.transform.localScale = new Vector3(0.04f, 0.4f, 0.04f);
        
        Material woodMat = new Material(Shader.Find("Standard"));
        woodMat.color = new Color(0.55f, 0.27f, 0.07f);
        woodMat.SetFloat("_Glossiness", 0f);
        handle.GetComponent<MeshRenderer>().material = woodMat;

        // 鋤頭部 (Head)
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(head.GetComponent<Collider>());
        head.transform.parent = hoeTool.transform;
        head.transform.localPosition = new Vector3(0f, -0.3f, 0.6f);
        head.transform.localRotation = Quaternion.identity;
        head.transform.localScale = new Vector3(0.15f, 0.05f, 0.2f);

        Material ironMat = new Material(Shader.Find("Standard"));
        ironMat.color = new Color(0.45f, 0.45f, 0.45f);
        ironMat.SetFloat("_Glossiness", 0.4f);
        head.GetComponent<MeshRenderer>().material = ironMat;
    }

    void CreateWateringCan()
    {
        wateringCanTool = new GameObject("Tool_WateringCan");
        wateringCanTool.transform.parent = armR;
        wateringCanTool.transform.localPosition = Vector3.zero;
        wateringCanTool.transform.localRotation = Quaternion.identity;

        // 壺身 (Body)
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(body.GetComponent<Collider>());
        body.transform.parent = wateringCanTool.transform;
        body.transform.localPosition = new Vector3(0f, -0.35f, 0.2f);
        body.transform.localRotation = Quaternion.identity;
        body.transform.localScale = new Vector3(0.18f, 0.15f, 0.18f);

        Material plasticMat = new Material(Shader.Find("Standard"));
        plasticMat.color = new Color(0.1f, 0.6f, 0.8f);
        plasticMat.SetFloat("_Glossiness", 0.2f);
        body.GetComponent<MeshRenderer>().material = plasticMat;

        // 壺嘴 (Spout)
        GameObject spout = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(spout.GetComponent<Collider>());
        spout.transform.parent = wateringCanTool.transform;
        spout.transform.localPosition = new Vector3(0f, -0.3f, 0.35f);
        spout.transform.localRotation = Quaternion.Euler(50f, 0f, 0f);
        spout.transform.localScale = new Vector3(0.04f, 0.15f, 0.04f);
        spout.GetComponent<MeshRenderer>().material = plasticMat;
    }

    void CreateShovel()
    {
        shovelTool = new GameObject("Tool_Shovel");
        shovelTool.transform.parent = armR;
        shovelTool.transform.localPosition = Vector3.zero;
        shovelTool.transform.localRotation = Quaternion.identity;

        // 柄 (Handle)
        GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(handle.GetComponent<Collider>());
        handle.transform.parent = shovelTool.transform;
        handle.transform.localPosition = new Vector3(0f, -0.3f, 0.2f);
        handle.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        handle.transform.localScale = new Vector3(0.04f, 0.4f, 0.04f);
        
        Material woodMat = new Material(Shader.Find("Standard"));
        woodMat.color = new Color(0.55f, 0.27f, 0.07f);
        woodMat.SetFloat("_Glossiness", 0f);
        handle.GetComponent<MeshRenderer>().material = woodMat;

        // 鏟子面 (Blade)
        GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(blade.GetComponent<Collider>());
        blade.transform.parent = shovelTool.transform;
        blade.transform.localPosition = new Vector3(0f, -0.3f, 0.55f);
        blade.transform.localRotation = Quaternion.Euler(15f, 0f, 0f);
        blade.transform.localScale = new Vector3(0.18f, 0.02f, 0.24f);

        Material ironMat = new Material(Shader.Find("Standard"));
        ironMat.color = new Color(0.5f, 0.5f, 0.5f);
        ironMat.SetFloat("_Glossiness", 0.3f);
        blade.GetComponent<MeshRenderer>().material = ironMat;
    }

    void UpdateToolVisibility()
    {
        if (hoeTool != null) hoeTool.SetActive(selectedSlot == 0);
        if (wateringCanTool != null) wateringCanTool.SetActive(selectedSlot == 2);
        if (shovelTool != null) shovelTool.SetActive(selectedSlot == 6); // 鏟子改成 Slot 6
        UpdateUI();
        UpdateHotbarUI();
        UpdatePreviewVisibility();
    }

    void UpdatePreviewVisibility()
    {
        if (previewPlot != null) previewPlot.SetActive(selectedSlot == 0 || selectedSlot == 1 || selectedSlot == 2);
        if (previewHouse != null) previewHouse.SetActive(selectedSlot == 5);
        if (previewFence != null) previewFence.SetActive(selectedSlot == 4);
    }

    void UpdateUI()
    {
        if (GameManager.instance != null && GameManager.instance.cropInfoText != null)
        {
            GameManager.instance.cropInfoText.gameObject.SetActive(false);
        }
    }

    void CreateHotbarUI()
    {
        GameObject canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null) return;

        // 建立主面板
        hotbarPanel = new GameObject("HotbarPanel");
        hotbarPanel.transform.parent = canvasGo.transform;
        
        RectTransform panelRt = hotbarPanel.AddComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0.5f, 0f); // 底部置中
        panelRt.anchorMax = new Vector2(0.5f, 0f);
        panelRt.pivot = new Vector2(0.5f, 0f);
        panelRt.anchoredPosition = new Vector2(0f, 20f);
        panelRt.sizeDelta = new Vector2(1070f, 70f); // 增加寬度以適應 7 個槽

        Image panelImg = hotbarPanel.AddComponent<Image>();
        panelImg.color = new Color(0.05f, 0.05f, 0.05f, 0.75f); // 質感暗黑底色

        // 用來存 7 個 Slot 的背景與文字元件以利動態更新
        slotBackgrounds = new Image[7];
        slotTexts = new Text[7];

        string[] toolNames = { "開墾", "播種/收成", "澆水", "飼育動物", "蓋柵欄", "蓋房", "鏟除" };
        string[] toolKeys = { "1", "2", "3", "4", "5", "6", "7" };
        string[] toolCosts = { "", "", "", "", "", "", "" };

        for (int i = 0; i < 7; i++)
        {
            // 建立 Slot 容器
            GameObject slotGo = new GameObject("Slot_" + i);
            slotGo.transform.parent = hotbarPanel.transform;

            RectTransform slotRt = slotGo.AddComponent<RectTransform>();
            slotRt.anchorMin = new Vector2(0.5f, 0.5f);
            slotRt.anchorMax = new Vector2(0.5f, 0.5f);
            slotRt.pivot = new Vector2(0.5f, 0.5f);
            slotRt.anchoredPosition = new Vector2(-450f + i * 150f, 0f); // 對稱置中擺放
            slotRt.sizeDelta = new Vector2(140f, 50f);

            // 背景
            Image slotImg = slotGo.AddComponent<Image>();
            slotBackgrounds[i] = slotImg;

            // 文字
            GameObject textGo = new GameObject("Text");
            textGo.transform.parent = slotGo.transform;
            RectTransform textRt = textGo.AddComponent<RectTransform>();
            textRt.anchoredPosition = Vector2.zero;
            textRt.sizeDelta = new Vector2(140f, 50f);

            Text txt = textGo.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.fontSize = 16;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.text = string.Format("[{0}] {1}\n{2}", toolKeys[i], toolNames[i], toolCosts[i]);
            slotTexts[i] = txt;
        }

        UpdateHotbarUI();
    }

    void UpdateHotbarUI()
    {
        if (slotBackgrounds == null || slotTexts == null) return;

        string[] toolNames = { "開墾", "播種/收成", "澆水", "飼育動物", "蓋柵欄", "蓋房", "鏟除" };
        string[] toolKeys = { "1", "2", "3", "4", "5", "6", "7" };
        
        var currentCrop = FarmPlot.DefaultCropTypes[selectedCropIndex];
        string cropCostStr = string.Format(" ({0}:{1}元)", currentCrop.cropName, currentCrop.seedCost);

        var currentAnimal = Animal.DefaultAnimalInfos[selectedAnimalIndex];
        string animalCostStr = string.Format(" ({0}:{1}元)", currentAnimal.animalName, currentAnimal.cost);

        var currentHouse = DefaultHouseTypes[selectedHouseIndex];
        string houseCostStr = string.Format(" ({0}:{1}元)", currentHouse.name, currentHouse.cost);

        string[] toolCosts = { "", cropCostStr, "", animalCostStr, string.Format(" (10元) [R:{0}°]", fenceRotationAngle), houseCostStr, "" };

        for (int i = 0; i < 7; i++)
        {
            if (slotBackgrounds[i] == null || slotTexts[i] == null) continue;

            slotTexts[i].text = string.Format("[{0}] {1}\n{2}", toolKeys[i], toolNames[i], toolCosts[i]);

            if (i == selectedSlot)
            {
                // 選中狀態：金色/鮮黃色外觀，文字為黑色
                slotBackgrounds[i].color = new Color(0.95f, 0.75f, 0.2f, 0.9f);
                slotTexts[i].color = Color.black;
                slotTexts[i].fontStyle = FontStyle.Bold;
            }
            else
            {
                // 未選中狀態：深色外觀，文字為灰色
                slotBackgrounds[i].color = new Color(0.18f, 0.18f, 0.18f, 0.8f);
                slotTexts[i].color = new Color(0.85f, 0.85f, 0.85f, 1f);
                slotTexts[i].fontStyle = FontStyle.Normal;
            }
        }
    }

    void CreatePreview()
    {
        preview = new GameObject("__Preview");
        
        previewMat = new Material(Shader.Find("Standard"));
        previewMat.SetFloat("_Mode", 3);
        previewMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        previewMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        previewMat.SetInt("_ZWrite", 0);
        previewMat.DisableKeyword("_ALPHATEST_ON");
        previewMat.EnableKeyword("_ALPHABLEND_ON");
        previewMat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        previewMat.renderQueue = 3000;
        previewMat.color = new Color(0f, 0.5f, 1f, 0.5f);

        // 建立農地預覽子物件
        previewPlot = new GameObject("PlotPreview");
        previewPlot.transform.parent = preview.transform;
        previewPlot.transform.localPosition = Vector3.zero;
        previewPlot.transform.localRotation = Quaternion.identity;
        AddRoundedSquareVisuals(previewPlot, previewMat);

        // 建立房屋預覽子物件
        previewHouse = new GameObject("HousePreview");
        previewHouse.transform.parent = preview.transform;
        previewHouse.transform.localPosition = Vector3.zero;
        previewHouse.transform.localRotation = Quaternion.identity;
        AddHouseVisuals(previewHouse, 0, previewMat, previewMat, previewMat, previewMat);

        // 建立柵欄預覽子物件
        previewFence = new GameObject("FencePreview");
        previewFence.transform.parent = preview.transform;
        previewFence.transform.localPosition = Vector3.zero;
        previewFence.transform.localRotation = Quaternion.identity;
        AddFenceVisuals(previewFence, previewMat);

        preview.SetActive(false);
    }

    void RebuildPreviewHouse(int houseTypeIndex)
    {
        if (previewHouse != null)
        {
            Destroy(previewHouse);
        }
        previewHouse = new GameObject("HousePreview");
        previewHouse.transform.parent = preview.transform;
        previewHouse.transform.localPosition = Vector3.zero;
        previewHouse.transform.localRotation = Quaternion.identity;
        
        AddHouseVisuals(previewHouse, houseTypeIndex, previewMat, previewMat, previewMat, previewMat);
        previewHouse.SetActive(selectedSlot == 5);
    }

    void AddHouseVisuals(GameObject parent, int typeIndex, Material wallMat, Material roofMat, Material doorMat, Material windowMat)
    {
        HouseBuilder.BuildCozyHouse(parent, typeIndex, wallMat, roofMat, doorMat, windowMat);
    }

    void AddRoundedSquareVisuals(GameObject parent, Material mat)
    {
        // 優化大量生成之農田視覺，改用單個 Cube 以免造成嚴重卡頓 (共減少 43200 個子物件)
        if (parent.name == "FarmPlot")
        {
            CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 0.05f, 0f), new Vector3(0.95f, 0.9f, 0.95f), parent.transform, mat);
            return;
        }

        // === 1. 下半部分 (Y: -0.5 到 0.3) ===
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, -0.1f, 0f), new Vector3(0.8f, 0.8f, 0.8f), parent.transform, mat);
        
        CreateChildPart(PrimitiveType.Cube, new Vector3(0.4f, -0.1f, 0f), new Vector3(0.2f, 0.8f, 0.8f), parent.transform, mat);
        CreateChildPart(PrimitiveType.Cube, new Vector3(-0.4f, -0.1f, 0f), new Vector3(0.2f, 0.8f, 0.8f), parent.transform, mat);
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, -0.1f, 0.4f), new Vector3(0.8f, 0.8f, 0.2f), parent.transform, mat);
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, -0.1f, -0.4f), new Vector3(0.8f, 0.8f, 0.2f), parent.transform, mat);

        CreateChildPart(PrimitiveType.Cylinder, new Vector3(0.4f, -0.1f, 0.4f), new Vector3(0.2f, 0.4f, 0.2f), parent.transform, mat);
        CreateChildPart(PrimitiveType.Cylinder, new Vector3(-0.4f, -0.1f, 0.4f), new Vector3(0.2f, 0.4f, 0.2f), parent.transform, mat);
        CreateChildPart(PrimitiveType.Cylinder, new Vector3(0.4f, -0.1f, -0.4f), new Vector3(0.2f, 0.4f, 0.2f), parent.transform, mat);
        CreateChildPart(PrimitiveType.Cylinder, new Vector3(-0.4f, -0.1f, -0.4f), new Vector3(0.2f, 0.4f, 0.2f), parent.transform, mat);

        // === 2. 上半部分 (Y: 0.3 到 0.5) ===
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 0.4f, 0f), new Vector3(0.8f, 0.2f, 0.8f), parent.transform, mat);

        CreateChildPart(PrimitiveType.Cylinder, new Vector3(0.4f, 0.4f, 0f), Quaternion.Euler(90f, 0f, 0f), new Vector3(0.2f, 0.4f, 0.2f), parent.transform, mat);
        CreateChildPart(PrimitiveType.Cylinder, new Vector3(-0.4f, 0.4f, 0f), Quaternion.Euler(90f, 0f, 0f), new Vector3(0.2f, 0.4f, 0.2f), parent.transform, mat);
        CreateChildPart(PrimitiveType.Cylinder, new Vector3(0f, 0.4f, 0.4f), Quaternion.Euler(0f, 0f, 90f), new Vector3(0.2f, 0.4f, 0.2f), parent.transform, mat);
        CreateChildPart(PrimitiveType.Cylinder, new Vector3(0f, 0.4f, -0.4f), Quaternion.Euler(0f, 0f, 90f), new Vector3(0.2f, 0.4f, 0.2f), parent.transform, mat);

        CreateChildPart(PrimitiveType.Sphere, new Vector3(0.4f, 0.4f, 0.4f), new Vector3(0.2f, 0.2f, 0.2f), parent.transform, mat);
        CreateChildPart(PrimitiveType.Sphere, new Vector3(-0.4f, 0.4f, 0.4f), new Vector3(0.2f, 0.2f, 0.2f), parent.transform, mat);
        CreateChildPart(PrimitiveType.Sphere, new Vector3(0.4f, 0.4f, -0.4f), new Vector3(0.2f, 0.2f, 0.2f), parent.transform, mat);
        CreateChildPart(PrimitiveType.Sphere, new Vector3(-0.4f, 0.4f, -0.4f), new Vector3(0.2f, 0.2f, 0.2f), parent.transform, mat);
    }

    void CreateChildPart(PrimitiveType type, Vector3 localPos, Vector3 localScale, Transform parent, Material mat)
    {
        CreateChildPart(type, localPos, Quaternion.identity, localScale, parent, mat);
    }

    void CreateChildPart(PrimitiveType type, Vector3 localPos, Quaternion localRot, Vector3 localScale, Transform parent, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        Destroy(part.GetComponent<Collider>());
        part.transform.parent = parent;
        part.transform.localPosition = localPos;
        part.transform.localRotation = localRot;
        part.transform.localScale = localScale;
        part.GetComponent<MeshRenderer>().material = mat;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            SaveGame();
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            LoadGame();
        }

        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        // 揮手動畫計時
        if (isSwinging)
        {
            swingTimer += Time.deltaTime;
            float progress = swingTimer / swingDuration;
            if (progress >= 1f)
            {
                isSwinging = false;
                if (armR != null) armR.localRotation = Quaternion.identity;
            }
            else
            {
                float angle = Mathf.Sin(progress * Mathf.PI) * -60f;
                armR.localRotation = Quaternion.Euler(angle, 0f, 0f);
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha1)) { selectedSlot = 0; UpdateToolVisibility(); }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            if (selectedSlot == 1)
            {
                selectedCropIndex = (selectedCropIndex + 1) % FarmPlot.DefaultCropTypes.Length;
            }
            selectedSlot = 1;
            UpdateToolVisibility();
        }
        if (Input.GetKeyDown(KeyCode.Alpha3)) { selectedSlot = 2; UpdateToolVisibility(); }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            if (selectedSlot == 3)
            {
                selectedAnimalIndex = (selectedAnimalIndex + 1) % Animal.DefaultAnimalInfos.Length;
            }
            selectedSlot = 3;
            UpdateToolVisibility();
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            if (selectedSlot == 4)
            {
                fenceRotationAngle = (fenceRotationAngle + 90f) % 360f;
            }
            selectedSlot = 4;
            UpdateToolVisibility();
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            if (selectedSlot == 5)
            {
                selectedHouseIndex = (selectedHouseIndex + 1) % DefaultHouseTypes.Length;
                RebuildPreviewHouse(selectedHouseIndex);
            }
            selectedSlot = 5;
            UpdateToolVisibility();
        }
        if (Input.GetKeyDown(KeyCode.Alpha7)) { selectedSlot = 6; UpdateToolVisibility(); }

        // R/Tab 切換
        if (selectedSlot == 1 && (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Tab)))
        {
            selectedCropIndex = (selectedCropIndex + 1) % FarmPlot.DefaultCropTypes.Length;
            UpdateToolVisibility();
        }
        if (selectedSlot == 3 && (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Tab)))
        {
            selectedAnimalIndex = (selectedAnimalIndex + 1) % Animal.DefaultAnimalInfos.Length;
            UpdateToolVisibility();
        }
        if (selectedSlot == 4 && (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Tab)))
        {
            fenceRotationAngle = (fenceRotationAngle + 90f) % 360f;
            UpdateToolVisibility();
        }
        if (selectedSlot == 5 && (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Tab)))
        {
            selectedHouseIndex = (selectedHouseIndex + 1) % DefaultHouseTypes.Length;
            RebuildPreviewHouse(selectedHouseIndex);
            UpdateToolVisibility();
        }

        // Raycast (如果為走路模式，則從螢幕正中心發射射線；種田模式則使用滑鼠游標位置)
        Vector3 screenPos = GameManager.isWalkingMode 
            ? new Vector3(Screen.width / 2f, Screen.height / 2f, 0f) 
            : Input.mousePosition;
        Ray ray = cam.ScreenPointToRay(screenPos);

        bool didHit = Physics.Raycast(ray, out RaycastHit info, 200f);

        if (!didHit)
        {
            preview.SetActive(false);
            return;
        }

        // 排除自身預覽物件
        if (info.collider.name == "__Preview" || info.collider.transform.parent?.name == "__Preview" || info.collider.transform.parent?.parent?.name == "__Preview")
        {
            preview.SetActive(false);
            return;
        }

        bool isFarmPlot = info.collider.name == "FarmPlot";
        bool isTerrain = info.collider.name == "TerrainMesh";
        bool isHouse = info.collider.name == "House";
        bool isFence = info.collider.name == "Fence";
        bool isAnimal = info.collider.GetComponentInParent<Animal>() != null || info.collider.GetComponent<Animal>() != null;

        // 預覽邏輯
        if (selectedSlot == 0 && isTerrain) // 開墾
        {
            Vector3 pos = SnapToSurface(info);
            bool blocked = IsObjectAt(pos, 0.4f);
            previewMat.color = blocked
                ? new Color(1f, 0.1f, 0.1f, 0.5f)
                : new Color(0f, 0.5f, 1f, 0.5f);
            
            float raisedHeight = 0.35f;
            preview.transform.position = pos + info.normal * (raisedHeight / 2f);
            preview.transform.rotation = Quaternion.FromToRotation(Vector3.up, info.normal);
            preview.transform.localScale = new Vector3(1f, raisedHeight, 1f);
            preview.SetActive(true);
        }
        else if (selectedSlot == 1 && isFarmPlot) // 播種
        {
            preview.transform.position = info.collider.transform.position + info.collider.transform.up * 0.2f;
            preview.transform.rotation = info.collider.transform.rotation;
            preview.transform.localScale = Vector3.one * 0.35f;
            previewMat.color = new Color(0.2f, 1f, 0.2f, 0.6f);
            preview.SetActive(true);
        }
        else if (selectedSlot == 2 && isFarmPlot) // 澆水
        {
            preview.transform.position = info.collider.transform.position + info.collider.transform.up * 0.2f;
            preview.transform.rotation = info.collider.transform.rotation;
            preview.transform.localScale = Vector3.one * 0.35f;
            previewMat.color = new Color(0f, 0.6f, 1f, 0.6f);
            preview.SetActive(true);
        }
        else if (selectedSlot == 3 && (isTerrain || isAnimal)) // 飼育動物
        {
            Animal targetAnimal = info.collider.GetComponentInParent<Animal>() ?? info.collider.GetComponent<Animal>();
            preview.transform.position = isAnimal && targetAnimal != null
                ? targetAnimal.transform.position
                : SnapToSurface(info);
            preview.transform.rotation = Quaternion.identity;
            preview.transform.localScale = isAnimal ? Vector3.one * 0.8f : Vector3.one * 0.5f;
            previewMat.color = isAnimal ? new Color(1f, 0.9f, 0.2f, 0.6f) : new Color(0.2f, 0.9f, 0.4f, 0.5f);
            preview.SetActive(true);
        }
        else if (selectedSlot == 4 && isTerrain) // 蓋柵欄
        {
            Vector3 pos = SnapToSurface(info);
            bool blocked = IsObjectAt(pos, 0.4f);
            previewMat.color = blocked
                ? new Color(1f, 0.1f, 0.1f, 0.5f)
                : new Color(0f, 0.8f, 0.2f, 0.5f);

            preview.transform.position = pos;
            preview.transform.rotation = Quaternion.FromToRotation(Vector3.up, info.normal) * Quaternion.Euler(0f, fenceRotationAngle, 0f);
            preview.transform.localScale = Vector3.one;
            preview.SetActive(true);
        }
        else if (selectedSlot == 5 && isTerrain) // 蓋房屋
        {
            Vector3 pos = SnapToSurface(info);
            bool blocked = IsObjectInHouseArea(pos);
            previewMat.color = blocked
                ? new Color(1f, 0.1f, 0.1f, 0.5f)
                : new Color(0f, 0.8f, 0.2f, 0.5f);

            preview.transform.position = pos;
            preview.transform.rotation = Quaternion.FromToRotation(Vector3.up, info.normal);
            preview.transform.localScale = Vector3.one;
            preview.SetActive(true);
        }
        else if (selectedSlot == 6 && (isFarmPlot || isHouse || isFence || isAnimal)) // 鏟除
        {
            preview.transform.rotation = info.collider.transform.rotation;
            if (isHouse)
            {
                BoxCollider targetBc = info.collider.GetComponent<BoxCollider>();
                if (targetBc != null)
                {
                    preview.transform.localScale = targetBc.size * 1.02f;
                    preview.transform.position = info.collider.transform.TransformPoint(targetBc.center);
                }
                else
                {
                    preview.transform.localScale = new Vector3(4.05f, 3.05f, 4.05f);
                    preview.transform.position = info.collider.transform.position;
                }
            }
            else if (isFarmPlot)
            {
                preview.transform.localScale = new Vector3(1.05f, 0.37f, 1.05f);
                preview.transform.position = info.collider.transform.position;
            }
            else if (isFence)
            {
                preview.transform.localScale = new Vector3(1.05f, 1.25f, 1.05f);
                preview.transform.position = info.collider.transform.position;
            }
            else
            {
                preview.transform.localScale = Vector3.one * 0.9f;
                preview.transform.position = info.collider.transform.position;
            }
            previewMat.color = new Color(1f, 0.1f, 0.1f, 0.6f);
            preview.SetActive(true);
        }
        else
        {
            preview.SetActive(false);
        }

        // 顯示作物資訊
        if (isFarmPlot)
        {
            FarmPlot fp = info.collider.GetComponent<FarmPlot>();
            if (fp != null && GameManager.instance != null && GameManager.instance.cropInfoText != null)
            {
                string infoStr = "";
                if (fp.state == FarmPlot.CropState.Empty)
                {
                    infoStr = "空置的農地";
                }
                else
                {
                    var ct = fp.cropTypes[fp.selectedCrop];
                    string waterStr = fp.isWatered ? "已澆水" : "缺水（停止生長）";
                    string placeStr = fp.IsInsideGreenhouse() ? "【溫室加速中 x" + fp.greenhouseGrowthMultiplier + "】" : "【戶外一般】";
                    
                    if (fp.state == FarmPlot.CropState.Growing)
                    {
                        float percent = Mathf.Clamp01(fp.timer / ct.growTime) * 100f;
                        infoStr = $"{ct.cropName} (生長中 {percent:F0}%) - {waterStr}\n{placeStr}";
                    }
                    else if (fp.state == FarmPlot.CropState.Ready)
                    {
                        infoStr = $"{ct.cropName} (已成熟，可收割！) - {placeStr}";
                    }
                }
                GameManager.instance.cropInfoText.text = infoStr;
                GameManager.instance.cropInfoText.gameObject.SetActive(true);
            }
        }
        else
        {
            if (GameManager.instance != null && GameManager.instance.cropInfoText != null)
            {
                GameManager.instance.cropInfoText.gameObject.SetActive(false);
            }
        }

        // 點擊邏輯
        if (Input.GetMouseButtonDown(0))
        {
            if (selectedSlot == 0 && isTerrain) // 開墾
            {
                Vector3 pos = SnapToSurface(info);
                if (!IsObjectAt(pos, 0.4f))
                {
                    CreateFarmPlot(pos, info.normal);
                    TriggerSwing();
                }
            }
            else if (selectedSlot == 1 && isFarmPlot) // 播種/收成
            {
                FarmPlot fp = info.collider.GetComponent<FarmPlot>();
                if (fp == null) return;
                if (fp.state == FarmPlot.CropState.Ready)
                {
                    if (fp.TryHarvest()) TriggerSwing();
                }
                else if (fp.state == FarmPlot.CropState.Empty)
                {
                    int cost = FarmPlot.DefaultCropTypes[selectedCropIndex].seedCost;
                    if (GameManager.instance.SpendCoins(cost))
                    {
                        if (fp.TryPlant(selectedCropIndex)) TriggerSwing();
                    }
                }
            }
            else if (selectedSlot == 2 && isFarmPlot) // 澆水
            {
                FarmPlot fp = info.collider.GetComponent<FarmPlot>();
                if (fp == null) return;
                if (fp.state == FarmPlot.CropState.Growing && !fp.isWatered)
                {
                    if (fp.TryWater()) TriggerSwing();
                }
            }
            else if (selectedSlot == 3) // 飼育動物
            {
                if (isAnimal)
                {
                    Animal animal = info.collider.GetComponentInParent<Animal>() ?? info.collider.GetComponent<Animal>();
                    if (animal != null)
                    {
                        animal.Interact();
                        TriggerSwing();
                    }
                }
                else if (isTerrain)
                {
                    Vector3 pos = SnapToSurface(info);
                    if (!IsObjectAt(pos, 0.4f))
                    {
                        int cost = Animal.DefaultAnimalInfos[selectedAnimalIndex].cost;
                        if (GameManager.instance.SpendCoins(cost))
                        {
                            GameObject animalGo = new GameObject("Animal_" + Animal.DefaultAnimalInfos[selectedAnimalIndex].animalName);
                            animalGo.transform.position = pos + Vector3.up * 0.1f;
                            Animal animal = animalGo.AddComponent<Animal>();
                            animal.Init((Animal.AnimalType)selectedAnimalIndex);
                            TriggerSwing();

                            if (AchievementManager.instance != null)
                            {
                                AchievementManager.instance.TrackProgress("animals_bought", 1);
                            }
                        }
                    }
                }
            }
            else if (selectedSlot == 4 && isTerrain) // 蓋柵欄
            {
                Vector3 pos = SnapToSurface(info);
                if (!IsObjectAt(pos, 0.4f))
                {
                    if (GameManager.instance.SpendCoins(10))
                    {
                        CreateFence(pos, info.normal, fenceRotationAngle);
                        TriggerSwing();
                    }
                }
            }
            else if (selectedSlot == 5 && isTerrain) // 蓋房屋
            {
                Vector3 pos = SnapToSurface(info);
                if (!IsObjectInHouseArea(pos))
                {
                    int cost = DefaultHouseTypes[selectedHouseIndex].cost;
                    if (GameManager.instance.SpendCoins(cost))
                    {
                        CreateHouse(pos, info.normal);
                        TriggerSwing();
                    }
                }
            }
            else if (selectedSlot == 6 && (isFarmPlot || isHouse || isFence || isAnimal)) // 鏟除
            {
                if (isAnimal)
                {
                    Animal animal = info.collider.GetComponentInParent<Animal>() ?? info.collider.GetComponent<Animal>();
                    if (animal != null)
                    {
                        Destroy(animal.gameObject);
                        TriggerSwing();
                    }
                }
                else
                {
                    Destroy(info.collider.gameObject);
                    TriggerSwing();
                }
            }
        }
    }

    void TriggerSwing()
    {
        isSwinging = true;
        swingTimer = 0f;
    }

    Vector3 SnapToSurface(RaycastHit h)
    {
        return new Vector3(
            Mathf.Round(h.point.x),
            h.point.y + 0.05f,
            Mathf.Round(h.point.z)
        );
    }

    bool IsObjectAt(Vector3 pos, float radius)
    {
        Collider[] hits = Physics.OverlapSphere(pos, radius);
        foreach (var c in hits)
        {
            if (c != null && (c.name == "FarmPlot" || c.name == "House" || c.name == "Fence" || c.GetComponentInParent<Animal>() != null))
                return true;
        }
        return false;
    }

    bool IsObjectInHouseArea(Vector3 pos)
    {
        Collider[] hits = Physics.OverlapBox(pos, new Vector3(1.9f, 0.5f, 1.9f), Quaternion.identity);
        foreach (var c in hits)
        {
            if (c != null && (c.name == "FarmPlot" || c.name == "House" || c.name == "Fence" || c.GetComponentInParent<Animal>() != null))
                return true;
        }
        return false;
    }

    GameObject CreateFence(Vector3 pos, Vector3 normal, float rotationAngle)
    {
        GameObject go = new GameObject("Fence");
        go.transform.position = pos;
        go.transform.rotation = Quaternion.FromToRotation(Vector3.up, normal) * Quaternion.Euler(0f, rotationAngle, 0f);

        BoxCollider bc = go.AddComponent<BoxCollider>();
        bc.size = new Vector3(1f, 1.2f, 1f);
        bc.center = new Vector3(0f, 0.6f, 0f);

        Material woodMat = new Material(Shader.Find("Standard"));
        woodMat.color = new Color(0.55f, 0.35f, 0.2f); // 柵欄木頭色
        woodMat.SetFloat("_Glossiness", 0f);

        AddFenceVisuals(go, woodMat);
        return go;
    }

    void AddFenceVisuals(GameObject parent, Material woodMat)
    {
        // 兩個主立柱
        CreateChildPart(PrimitiveType.Cube, new Vector3(-0.45f, 0.6f, 0f), new Vector3(0.12f, 1.2f, 0.12f), parent.transform, woodMat);
        CreateChildPart(PrimitiveType.Cube, new Vector3(0.45f, 0.6f, 0f), new Vector3(0.12f, 1.2f, 0.12f), parent.transform, woodMat);

        // 兩條橫檔
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 0.85f, 0f), new Vector3(1f, 0.08f, 0.08f), parent.transform, woodMat);
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 0.35f, 0f), new Vector3(1f, 0.08f, 0.08f), parent.transform, woodMat);
    }

    GameObject CreateHouse(Vector3 pos, Vector3 normal)
    {
        GameObject go = new GameObject("House_" + selectedHouseIndex);
        go.transform.position = pos;
        go.transform.rotation = Quaternion.FromToRotation(Vector3.up, normal);

        var houseInfo = DefaultHouseTypes[selectedHouseIndex];

        // BoxCollider matching height
        BoxCollider bc = go.AddComponent<BoxCollider>();
        bc.size = new Vector3(houseInfo.width, houseInfo.height, houseInfo.depth);
        bc.center = new Vector3(0f, houseInfo.height / 2f, 0f);

        // 創件各式精美材質
        Material wallMat = new Material(Shader.Find("Standard"));
        wallMat.SetFloat("_Glossiness", 0f);

        Material roofMat = new Material(Shader.Find("Standard"));
        roofMat.SetFloat("_Glossiness", 0.1f);

        Material doorMat = new Material(Shader.Find("Standard"));
        doorMat.SetFloat("_Glossiness", 0f);

        Material windowMat = new Material(Shader.Find("Standard"));
        windowMat.SetFloat("_Glossiness", 0.8f);

        if (selectedHouseIndex == 0) // 小木屋
        {
            wallMat.color = new Color(0.9f, 0.85f, 0.75f); // 米白
            roofMat.color = new Color(0.8f, 0.25f, 0.25f); // 紅色屋頂
            doorMat.color = new Color(0.45f, 0.27f, 0.15f); // 深褐木門
            windowMat.color = new Color(0.6f, 0.85f, 0.95f); // 水藍
        }
        else if (selectedHouseIndex == 1) // 現代別墅
        {
            wallMat.color = new Color(0.95f, 0.95f, 0.95f); // 白色
            roofMat.color = new Color(0.2f, 0.2f, 0.2f); // 深灰
            doorMat.color = new Color(0.12f, 0.12f, 0.12f); // 黑色
            windowMat.color = new Color(0.45f, 0.75f, 0.95f); // 天藍
        }
        else // 紅頂穀倉
        {
            wallMat.color = new Color(0.7f, 0.15f, 0.15f); // 穀倉紅
            roofMat.color = new Color(0.85f, 0.85f, 0.85f); // 淺灰
            doorMat.color = new Color(0.85f, 0.85f, 0.85f); // 白色
            windowMat.color = new Color(0.2f, 0.2f, 0.2f); // 黑框
        }

        AddHouseVisuals(go, selectedHouseIndex, wallMat, roofMat, doorMat, windowMat);

        if (AchievementManager.instance != null)
        {
            AchievementManager.instance.TrackProgress("houses_built", 1);
        }
        return go;
    }

    GameObject CreateFarmPlot(Vector3 pos, Vector3 normal)
    {
        GameObject go = new GameObject("FarmPlot");
        go.transform.position = pos;
        go.transform.rotation = Quaternion.FromToRotation(Vector3.up, normal);
        
        float raisedHeight = 0.35f;
        go.transform.localScale = new Vector3(1f, raisedHeight, 1f);

        BoxCollider bc = go.AddComponent<BoxCollider>();
        bc.size = Vector3.one;

        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.45f, 0.27f, 0.15f); // 深褐色泥土
        mat.SetFloat("_Glossiness", 0f);

        AddRoundedSquareVisuals(go, mat);

        GameObject crop = new GameObject("CropVisualContainer");
        crop.transform.parent = go.transform;
        crop.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        crop.transform.localRotation = Quaternion.identity;
        crop.transform.localScale = Vector3.one;

        FarmPlot fp = go.AddComponent<FarmPlot>();
        fp.plotMaterial = mat;
        fp.cropVisual = crop;

        return go;
    }

    void GenerateDefaultGreenhousePlots()
    {
        // 1. 建立鋪石走道材質
        Material pathMat = new Material(Shader.Find("Standard"));
        pathMat.color = new Color(0.48f, 0.48f, 0.5f); // 灰石色
        pathMat.SetFloat("_Glossiness", 0f);

        GameObject pathsRoot = new GameObject("GreenhouseWalkways");
        pathsRoot.transform.position = Vector3.zero;

        // 2. 建立主走道 (X = 0f，Z = -40f 到 40f，連接前後大門，寬 5.0f 完美契合大門)
        GameObject centerVertPath = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(centerVertPath.GetComponent<Collider>());
        centerVertPath.name = "Walkway_CenterVert";
        centerVertPath.transform.parent = pathsRoot.transform;
        centerVertPath.transform.position = new Vector3(0f, 0.01f, 0f);
        centerVertPath.transform.localScale = new Vector3(5.0f, 0.02f, 80f);
        centerVertPath.GetComponent<MeshRenderer>().material = pathMat;

        // 3. 建立網格間跨線走道 (X = -20f, X = 20f 縱向走道；及 Z = -20f, Z = 0f, Z = 20f 橫向走道)
        // 縱向側走道 (寬度 5.0f)
        float[] vertXs = { -20f, 20f };
        foreach (float vx in vertXs)
        {
            GameObject vertPath = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(vertPath.GetComponent<Collider>());
            vertPath.name = "Walkway_SideVert_" + vx;
            vertPath.transform.parent = pathsRoot.transform;
            vertPath.transform.position = new Vector3(vx, 0.01f, 0f);
            vertPath.transform.localScale = new Vector3(5.0f, 0.02f, 80f);
            vertPath.GetComponent<MeshRenderer>().material = pathMat;
        }

        // 橫向跨線走道 (寬度 5.0f)
        float[] horizZs = { -20f, 0f, 20f };
        foreach (float hz in horizZs)
        {
            GameObject horizPath = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(horizPath.GetComponent<Collider>());
            horizPath.name = "Walkway_Horiz_" + hz;
            horizPath.transform.parent = pathsRoot.transform;
            horizPath.transform.position = new Vector3(0f, 0.01f, hz);
            horizPath.transform.localScale = new Vector3(80f, 0.02f, 5.0f);
            horizPath.GetComponent<MeshRenderer>().material = pathMat;
        }

        // 4. 生成 4x4 的大農田象限，每個象限由 15x15 個 1x1 的小農地組成，並完美居中
        float[] quadrantCenters = { -30f, -10f, 10f, 30f };
        
        int fieldPlotSize = 15;
        int halfSize = fieldPlotSize / 2;

        foreach (float qx in quadrantCenters)
        {
            foreach (float qz in quadrantCenters)
            {
                // 在每個 20x20 的區域中心生成 15x15 的小農田矩陣
                for (int dx = -halfSize; dx <= halfSize; dx++)
                {
                    for (int dz = -halfSize; dz <= halfSize; dz++)
                    {
                        Vector3 plotPos = new Vector3(qx + dx, 0.05f, qz + dz);
                        CreateFarmPlot(plotPos, Vector3.up);
                    }
                }
            }
        }
    }

    void OnDestroy()
    {
        if (preview != null) Destroy(preview);
    }

    [System.Serializable]
    public class SaveData
    {
        public int coins;
        public float timeOfDay;
        public int dayCount;
        public int weather;
        public System.Collections.Generic.List<PlotSaveData> plots = new System.Collections.Generic.List<PlotSaveData>();
        public System.Collections.Generic.List<AnimalSaveData> animals = new System.Collections.Generic.List<AnimalSaveData>();
        public System.Collections.Generic.List<StructureSaveData> structures = new System.Collections.Generic.List<StructureSaveData>();
    }

    [System.Serializable]
    public class PlotSaveData
    {
        public float px, py, pz;
        public float rx, ry, rz, rw;
        public float sx, sy, sz;
        public int cropState;
        public int selectedCrop;
        public bool isWatered;
        public float timer;
    }

    [System.Serializable]
    public class AnimalSaveData
    {
        public int animalType;
        public bool isBaby;
        public float px, py, pz;
        public float rx, ry, rz, rw;
    }

    [System.Serializable]
    public class StructureSaveData
    {
        public string type; // "Fence" or "House"
        public int houseTypeIndex; // if house
        public float px, py, pz;
        public float rx, ry, rz, rw;
        public float sx, sy, sz;
    }

    public void SaveGame()
    {
        SaveData data = new SaveData();

        // 1. 金幣
        if (GameManager.instance != null)
        {
            data.coins = GameManager.instance.coins;
        }
        else
        {
            data.coins = 100;
        }

        // 2. 時間與天氣
        if (WeatherSystem.instance != null)
        {
            data.timeOfDay = WeatherSystem.instance.timeOfDay;
            data.dayCount = WeatherSystem.instance.dayCount;
            data.weather = (int)WeatherSystem.instance.currentWeather;
        }

        // 3. 儲存所有 FarmPlot 狀態
        FarmPlot[] plots = GameObject.FindObjectsOfType<FarmPlot>();
        foreach (var plot in plots)
        {
            if (plot.gameObject.name.Contains("Preview")) continue;
            PlotSaveData pData = new PlotSaveData();
            pData.px = plot.transform.position.x;
            pData.py = plot.transform.position.y;
            pData.pz = plot.transform.position.z;
            pData.rx = plot.transform.rotation.x;
            pData.ry = plot.transform.rotation.y;
            pData.rz = plot.transform.rotation.z;
            pData.rw = plot.transform.rotation.w;
            pData.sx = plot.transform.localScale.x;
            pData.sy = plot.transform.localScale.y;
            pData.sz = plot.transform.localScale.z;
            pData.cropState = (int)plot.state;
            pData.selectedCrop = plot.selectedCrop;
            pData.isWatered = plot.isWatered;
            pData.timer = plot.timer;
            data.plots.Add(pData);
        }

        // 4. 儲存所有動物狀態
        Animal[] animals = GameObject.FindObjectsOfType<Animal>();
        foreach (var animal in animals)
        {
            AnimalSaveData aData = new AnimalSaveData();
            aData.animalType = (int)animal.type;
            aData.isBaby = animal.isBaby;
            aData.px = animal.transform.position.x;
            aData.py = animal.transform.position.y;
            aData.pz = animal.transform.position.z;
            aData.rx = animal.transform.rotation.x;
            aData.ry = animal.transform.rotation.y;
            aData.rz = animal.transform.rotation.z;
            aData.rw = animal.transform.rotation.w;
            data.animals.Add(aData);
        }

        // 5. 儲存建築 (Fences & Houses)
        foreach (var go in GameObject.FindObjectsOfType<GameObject>())
        {
            if (go.name == "Fence")
            {
                StructureSaveData sData = new StructureSaveData();
                sData.type = "Fence";
                sData.px = go.transform.position.x;
                sData.py = go.transform.position.y;
                sData.pz = go.transform.position.z;
                sData.rx = go.transform.rotation.x;
                sData.ry = go.transform.rotation.y;
                sData.rz = go.transform.rotation.z;
                sData.rw = go.transform.rotation.w;
                sData.sx = go.transform.localScale.x;
                sData.sy = go.transform.localScale.y;
                sData.sz = go.transform.localScale.z;
                data.structures.Add(sData);
            }
            else if (go.name.StartsWith("House"))
            {
                StructureSaveData sData = new StructureSaveData();
                sData.type = "House";
                sData.houseTypeIndex = 0;
                if (go.name.Contains("_"))
                {
                    int.TryParse(go.name.Split('_')[1], out sData.houseTypeIndex);
                }
                sData.px = go.transform.position.x;
                sData.py = go.transform.position.y;
                sData.pz = go.transform.position.z;
                sData.rx = go.transform.rotation.x;
                sData.ry = go.transform.rotation.y;
                sData.rz = go.transform.rotation.z;
                sData.rw = go.transform.rotation.w;
                sData.sx = go.transform.localScale.x;
                sData.sy = go.transform.localScale.y;
                sData.sz = go.transform.localScale.z;
                data.structures.Add(sData);
            }
        }

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("MiniGame_SaveFile", json);
        PlayerPrefs.Save();

        if (GameManager.instance != null)
        {
            GameManager.instance.ShowWarning("遊戲存檔成功！(已儲存金幣、作物、動物與建築)");
        }
        Debug.Log("[SaveSystem] Game saved successfully!");
    }

    public void LoadGame()
    {
        if (!PlayerPrefs.HasKey("MiniGame_SaveFile"))
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.ShowWarning("無可用的存檔資料！");
            }
            return;
        }

        string json = PlayerPrefs.GetString("MiniGame_SaveFile");
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        // 1. 金幣
        if (GameManager.instance != null)
        {
            GameManager.instance.coins = data.coins;
            GameManager.instance.AddCoins(0); // 觸發 UI 更新
        }

        // 2. 時間與氣候
        if (WeatherSystem.instance != null)
        {
            WeatherSystem.instance.timeOfDay = data.timeOfDay;
            WeatherSystem.instance.dayCount = data.dayCount;
            WeatherSystem.instance.SetWeather((WeatherSystem.Weather)data.weather);
        }

        // 3. 清理場景中現有動態物件避免重疊
        FarmPlot[] existingPlots = GameObject.FindObjectsOfType<FarmPlot>();
        foreach (var plot in existingPlots)
        {
            if (!plot.gameObject.name.Contains("Preview"))
            {
                Destroy(plot.gameObject);
            }
        }

        Animal[] existingAnimals = GameObject.FindObjectsOfType<Animal>();
        foreach (var animal in existingAnimals)
        {
            Destroy(animal.gameObject);
        }

        foreach (var go in GameObject.FindObjectsOfType<GameObject>())
        {
            if (go.name == "Fence" || go.name.StartsWith("House"))
            {
                Destroy(go);
            }
        }

        // 4. 重建 FarmPlots
        foreach (var pData in data.plots)
        {
            GameObject plotGo = CreateFarmPlot(new Vector3(pData.px, pData.py, pData.pz), Vector3.up);
            plotGo.transform.position = new Vector3(pData.px, pData.py, pData.pz);
            plotGo.transform.rotation = new Quaternion(pData.rx, pData.ry, pData.rz, pData.rw);
            plotGo.transform.localScale = new Vector3(pData.sx, pData.sy, pData.sz);

            FarmPlot plot = plotGo.GetComponent<FarmPlot>();
            if (plot != null)
            {
                plot.LoadPlotState((FarmPlot.CropState)pData.cropState, pData.selectedCrop, pData.isWatered, pData.timer);
            }
        }

        // 5. 重建動物
        foreach (var aData in data.animals)
        {
            GameObject animalGo = new GameObject("Animal_" + Animal.DefaultAnimalInfos[aData.animalType].animalName);
            animalGo.transform.position = new Vector3(aData.px, aData.py, aData.pz);
            animalGo.transform.rotation = new Quaternion(aData.rx, aData.ry, aData.rz, aData.rw);
            
            Animal animal = animalGo.AddComponent<Animal>();
            animal.type = (Animal.AnimalType)aData.animalType;
            animal.isBaby = aData.isBaby;
        }

        // 6. 重建建築 (Fences & Houses)
        foreach (var sData in data.structures)
        {
            if (sData.type == "Fence")
            {
                GameObject fenceGo = CreateFence(new Vector3(sData.px, sData.py, sData.pz), Vector3.up, 0f);
                if (fenceGo != null)
                {
                    fenceGo.transform.rotation = new Quaternion(sData.rx, sData.ry, sData.rz, sData.rw);
                    fenceGo.transform.localScale = new Vector3(sData.sx, sData.sy, sData.sz);
                }
            }
            else if (sData.type == "House")
            {
                int oldIndex = selectedHouseIndex;
                selectedHouseIndex = sData.houseTypeIndex;
                GameObject houseGo = CreateHouse(new Vector3(sData.px, sData.py, sData.pz), Vector3.up);
                if (houseGo != null)
                {
                    houseGo.transform.rotation = new Quaternion(sData.rx, sData.ry, sData.rz, sData.rw);
                    houseGo.transform.localScale = new Vector3(sData.sx, sData.sy, sData.sz);
                }
                selectedHouseIndex = oldIndex;
            }
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.ShowWarning("存檔已載入！");
        }
        Debug.Log("[SaveSystem] Game loaded successfully!");
    }

    void OnApplicationQuit()
    {
        SaveGame();
    }
}

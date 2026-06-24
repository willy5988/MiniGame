using UnityEngine;

public class FarmPlot : MonoBehaviour
{
    public enum CropState { Empty, Growing, Ready }
    public CropState state = CropState.Empty;

    public enum CropShape { Wheat, Carrot, Pumpkin, Tomato, Corn, Eggplant, Sunflower }

    [System.Serializable]
    public class CropType
    {
        public string cropName;
        public float growTime;
        public int seedCost;
        public int coinReward;
        public Color readyColor;
        public Vector3 maxScale;
        public CropShape cropShape;
    }

    public static readonly CropType[] DefaultCropTypes = new CropType[]
    {
        new CropType { cropName = "小麥", growTime = 8f, seedCost = 10, coinReward = 25, readyColor = Color.yellow, maxScale = new Vector3(1f, 1.1f, 1f), cropShape = CropShape.Wheat },
        new CropType { cropName = "胡蘿蔔", growTime = 12f, seedCost = 15, coinReward = 40, readyColor = new Color(1f, 0.5f, 0f), maxScale = new Vector3(1f, 1.15f, 1f), cropShape = CropShape.Carrot },
        new CropType { cropName = "番茄", growTime = 16f, seedCost = 25, coinReward = 75, readyColor = Color.red, maxScale = new Vector3(1.1f, 1.25f, 1.1f), cropShape = CropShape.Tomato },
        new CropType { cropName = "玉米", growTime = 18f, seedCost = 35, coinReward = 105, readyColor = new Color(0.95f, 0.9f, 0.1f), maxScale = new Vector3(1f, 1.0f, 1f), cropShape = CropShape.Corn },
        new CropType { cropName = "南瓜", growTime = 22f, seedCost = 40, coinReward = 130, readyColor = new Color(1f, 0.55f, 0f), maxScale = new Vector3(1.4f, 1.3f, 1.4f), cropShape = CropShape.Pumpkin },
        new CropType { cropName = "茄子", growTime = 25f, seedCost = 50, coinReward = 170, readyColor = new Color(0.35f, 0.15f, 0.5f), maxScale = new Vector3(1f, 1.2f, 1f), cropShape = CropShape.Eggplant },
        new CropType { cropName = "向日葵", growTime = 30f, seedCost = 60, coinReward = 210, readyColor = Color.yellow, maxScale = new Vector3(1f, 1.3f, 1f), cropShape = CropShape.Sunflower }
    };

    public CropType[] cropTypes;
    public int selectedCrop = 0;
    public GameObject cropVisual;
    public bool isWatered = false;

    public float timer = 0f;
    public Material plotMaterial;

    [Header("溫室加速設定")]
    [Tooltip("溫室內的作物生長速度倍率")]
    public float greenhouseGrowthMultiplier = 2.0f;

    private static readonly Color ColEmpty   = new Color(0.55f, 0.27f, 0.07f);
    private static readonly Color ColGrowing = new Color(0.95f, 0.85f, 0.1f);
    private static readonly Color ColWatered = new Color(0.25f, 0.15f, 0.08f); // 潮濕深泥土色

    void Awake()
    {
        if (cropTypes == null || cropTypes.Length == 0)
        {
            cropTypes = DefaultCropTypes;
        }
    }

    void Start()
    {
        if (plotMaterial == null)
        {
            Renderer r = GetComponentInChildren<Renderer>();
            if (r != null && r.gameObject != cropVisual)
            {
                plotMaterial = r.sharedMaterial;
            }
        }
        if (cropVisual != null)
        {
            cropVisual.SetActive(false);
        }
        SetPlotColor(ColEmpty);
    }

    void Update()
    {
        if (state != CropState.Growing) return;

        // 如果是雨天或雪天，且作物「不在」溫室內，自動視為已澆水，土壤也變濕潤色
        if (WeatherSystem.instance != null && 
            (WeatherSystem.instance.currentWeather == WeatherSystem.Weather.Rainy || 
             WeatherSystem.instance.currentWeather == WeatherSystem.Weather.Snowy))
        {
            if (!isWatered && !IsInsideGreenhouse())
            {
                isWatered = true;
                SetPlotColor(ColWatered);
            }
        }

        if (!isWatered) return; // 沒有澆水就暫停生長

        float delta = Time.deltaTime;
        if (IsInsideGreenhouse())
        {
            delta *= greenhouseGrowthMultiplier;
        }
        timer += delta;

        CropType ct = cropTypes[selectedCrop];
        float t = Mathf.Clamp01(timer / ct.growTime);
        if (cropVisual != null)
        {
            Vector3 targetLocal = Vector3.Lerp(Vector3.one * 0.1f, ct.maxScale, t);
            Vector3 parentScale = transform.localScale;
            cropVisual.transform.localScale = new Vector3(
                (targetLocal.x / parentScale.x) * 1.5f, // 稍微放大 1.5 倍使大田地作物更顯眼
                (targetLocal.y / parentScale.y) * 1.5f,
                (targetLocal.z / parentScale.z) * 1.5f
            );
        }
        if (timer >= ct.growTime)
        {
            state = CropState.Ready;
        }
    }

    // 由 ToolController/GridBuilder 呼叫播種
    public bool TryPlant(int cropIndex)
    {
        if (state != CropState.Empty) return false;
        selectedCrop = Mathf.Clamp(cropIndex, 0, cropTypes.Length - 1);
        state = CropState.Growing;
        timer = 0f;
        isWatered = false; // 新播種需要重新澆水
        SetPlotColor(ColEmpty); // 恢復成乾燥泥土色
        
        if (cropVisual != null)
        {
            GenerateCropVisuals(cropTypes[selectedCrop].cropShape);
            cropVisual.SetActive(true);
            
            Vector3 parentScale = transform.localScale;
            cropVisual.transform.localScale = new Vector3(
                (0.1f / parentScale.x) * 1.5f,
                (0.1f / parentScale.y) * 1.5f,
                (0.1f / parentScale.z) * 1.5f
            );
        }

        if (AchievementManager.instance != null)
        {
            AchievementManager.instance.TrackProgress("crops_planted", 1);
        }

        return true;
    }

    // 由 ToolController/GridBuilder 呼叫澆水
    public bool TryWater()
    {
        if (state != CropState.Growing || isWatered) return false;
        isWatered = true;
        SetPlotColor(ColWatered); // 變成濕潤泥土色
        return true;
    }

    // 由 ToolController/GridBuilder 呼叫收成
    public bool TryHarvest()
    {
        if (state != CropState.Ready) return false;
        GameManager.instance.AddCoins(cropTypes[selectedCrop].coinReward);
        state = CropState.Empty;
        isWatered = false;
        SetPlotColor(ColEmpty);
        if (cropVisual != null)
        {
            // 清除作物的視覺物件以利下次種植
            foreach (Transform child in cropVisual.transform)
            {
                Destroy(child.gameObject);
            }
            cropVisual.SetActive(false);
        }

        if (AchievementManager.instance != null)
        {
            AchievementManager.instance.TrackProgress("crops_harvested", 1);
        }

        return true;
    }

    void SetPlotColor(Color c)
    {
        if (plotMaterial != null)
            plotMaterial.color = c;
    }

    private void GenerateCropVisuals(CropShape shape)
    {
        // 先清除舊的子物件
        foreach (Transform child in cropVisual.transform)
        {
            Destroy(child.gameObject);
        }

        switch (shape)
        {
            case CropShape.Wheat:
                // 小麥 (4 detailed stalks with leaves and grain heads)
                // Stalk 1
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0.05f, 0.35f, 0.05f), Quaternion.Euler(5f, 0f, 5f), new Vector3(0.05f, 0.35f, 0.05f), Color.yellow);
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.08f, 0.67f, 0.07f), Quaternion.identity, new Vector3(0.08f, 0.15f, 0.08f), new Color(0.95f, 0.85f, 0.3f)); // grain head
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.03f, 0.3f, 0.03f), Quaternion.Euler(25f, 45f, 0f), new Vector3(0.12f, 0.02f, 0.04f), new Color(0.85f, 0.75f, 0.15f)); // leaf
                
                // Stalk 2
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(-0.06f, 0.4f, 0.02f), Quaternion.Euler(-4f, 0f, -6f), new Vector3(0.05f, 0.4f, 0.05f), Color.yellow);
                CreateCropPart(PrimitiveType.Cube, new Vector3(-0.09f, 0.77f, 0.01f), Quaternion.identity, new Vector3(0.09f, 0.16f, 0.09f), new Color(0.95f, 0.85f, 0.3f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(-0.04f, 0.35f, 0.01f), Quaternion.Euler(-25f, -45f, 0f), new Vector3(0.12f, 0.02f, 0.04f), new Color(0.85f, 0.75f, 0.15f));

                // Stalk 3
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0.02f, 0.38f, -0.06f), Quaternion.Euler(6f, 0f, -3f), new Vector3(0.05f, 0.38f, 0.05f), Color.yellow);
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.04f, 0.73f, -0.08f), Quaternion.identity, new Vector3(0.08f, 0.15f, 0.08f), new Color(0.95f, 0.85f, 0.3f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.01f, 0.32f, -0.04f), Quaternion.Euler(20f, -30f, 0f), new Vector3(0.12f, 0.02f, 0.04f), new Color(0.85f, 0.75f, 0.15f));

                // Stalk 4 (slightly shorter in center)
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(-0.02f, 0.32f, -0.01f), Quaternion.Euler(-2f, 0f, 2f), new Vector3(0.05f, 0.32f, 0.05f), Color.yellow);
                CreateCropPart(PrimitiveType.Cube, new Vector3(-0.03f, 0.61f, -0.01f), Quaternion.identity, new Vector3(0.07f, 0.12f, 0.07f), new Color(0.95f, 0.85f, 0.3f));
                break;

            case CropShape.Carrot:
                // 胡蘿蔔 (Realistic segmented root sticking out + thick leaves)
                // Segmented Root (tapering down)
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0f, 0.35f, 0f), Quaternion.identity, new Vector3(0.24f, 0.12f, 0.24f), new Color(1f, 0.45f, 0f)); // Top segment
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0f, 0.2f, 0f), Quaternion.identity, new Vector3(0.18f, 0.1f, 0.18f), new Color(1f, 0.45f, 0f));  // Mid segment
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0f, 0.08f, 0f), Quaternion.identity, new Vector3(0.11f, 0.06f, 0.11f), new Color(1f, 0.45f, 0f)); // Bottom tip
                
                // Leaves (reaching high)
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0f, 0.52f, 0f), Quaternion.identity, new Vector3(0.04f, 0.1f, 0.04f), new Color(0.1f, 0.7f, 0.2f)); // main leaf stem
                
                CreateCropPart(PrimitiveType.Cube, new Vector3(0f, 0.67f, 0f), Quaternion.Euler(15f, 45f, 0f), new Vector3(0.15f, 0.25f, 0.15f), new Color(0.1f, 0.65f, 0.2f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.1f, 0.64f, -0.08f), Quaternion.Euler(-20f, 20f, -15f), new Vector3(0.12f, 0.22f, 0.12f), new Color(0.1f, 0.7f, 0.2f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(-0.1f, 0.64f, 0.08f), Quaternion.Euler(20f, -20f, 15f), new Vector3(0.12f, 0.22f, 0.12f), new Color(0.1f, 0.7f, 0.2f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.08f, 0.6f, 0.08f), Quaternion.Euler(10f, -40f, 25f), new Vector3(0.1f, 0.2f, 0.1f), new Color(0.1f, 0.6f, 0.18f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(-0.08f, 0.6f, -0.08f), Quaternion.Euler(-10f, 40f, -25f), new Vector3(0.1f, 0.2f, 0.1f), new Color(0.1f, 0.6f, 0.18f));
                break;

            case CropShape.Tomato:
                // 番茄 (Trellis/Vine look, central stem + side branches + 4 tomatoes with green sepals)
                // Central Sturdy Stem
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0f, 0.4f, 0f), Quaternion.identity, new Vector3(0.06f, 0.4f, 0.06f), new Color(0.1f, 0.55f, 0.15f));
                
                // Side Branch 1 (slanted)
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0.08f, 0.45f, 0.05f), Quaternion.Euler(0f, 30f, 45f), new Vector3(0.03f, 0.12f, 0.03f), new Color(0.1f, 0.55f, 0.15f));
                // Side Branch 2 (slanted)
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(-0.08f, 0.3f, -0.05f), Quaternion.Euler(0f, -30f, -45f), new Vector3(0.03f, 0.12f, 0.03f), new Color(0.1f, 0.55f, 0.15f));

                // 4 Tomatoes with green sepals on top
                // Tomato 1
                CreateCropPart(PrimitiveType.Sphere, new Vector3(0.16f, 0.42f, 0.08f), Quaternion.identity, new Vector3(0.2f, 0.2f, 0.2f), new Color(0.9f, 0.1f, 0.1f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.16f, 0.52f, 0.08f), Quaternion.identity, new Vector3(0.08f, 0.02f, 0.08f), new Color(0.1f, 0.45f, 0.1f)); // Sepal
                
                // Tomato 2
                CreateCropPart(PrimitiveType.Sphere, new Vector3(-0.16f, 0.26f, -0.08f), Quaternion.identity, new Vector3(0.18f, 0.18f, 0.18f), new Color(0.95f, 0.15f, 0.1f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(-0.16f, 0.35f, -0.08f), Quaternion.identity, new Vector3(0.07f, 0.02f, 0.07f), new Color(0.1f, 0.45f, 0.1f));
                
                // Tomato 3
                CreateCropPart(PrimitiveType.Sphere, new Vector3(0.04f, 0.6f, -0.1f), Quaternion.identity, new Vector3(0.16f, 0.16f, 0.16f), new Color(0.9f, 0.1f, 0.1f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.04f, 0.68f, -0.1f), Quaternion.identity, new Vector3(0.06f, 0.02f, 0.06f), new Color(0.1f, 0.45f, 0.1f));

                // Tomato 4 (slightly unripened, orange-red)
                CreateCropPart(PrimitiveType.Sphere, new Vector3(-0.06f, 0.55f, 0.1f), Quaternion.identity, new Vector3(0.15f, 0.15f, 0.15f), new Color(0.95f, 0.45f, 0.1f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(-0.06f, 0.62f, 0.1f), Quaternion.identity, new Vector3(0.06f, 0.02f, 0.06f), new Color(0.1f, 0.45f, 0.1f));

                // Bushy Leaves
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.08f, 0.65f, 0.08f), Quaternion.Euler(15f, 15f, 40f), new Vector3(0.18f, 0.03f, 0.08f), new Color(0.1f, 0.5f, 0.12f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(-0.08f, 0.45f, -0.08f), Quaternion.Euler(-15f, -15f, -40f), new Vector3(0.15f, 0.03f, 0.08f), new Color(0.1f, 0.5f, 0.12f));
                break;

            case CropShape.Corn:
                // 玉米 (Tall green stalk + arching leaves + 2 ears with peeling husks + top tassel)
                // Tall Stalk
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0f, 0.45f, 0f), Quaternion.identity, new Vector3(0.05f, 0.45f, 0.05f), new Color(0.1f, 0.55f, 0.15f));
                
                // Arching Leaves
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.14f, 0.45f, 0.05f), Quaternion.Euler(15f, 0f, 45f), new Vector3(0.28f, 0.02f, 0.08f), new Color(0.1f, 0.55f, 0.15f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(-0.14f, 0.6f, -0.05f), Quaternion.Euler(-15f, 0f, -45f), new Vector3(0.28f, 0.02f, 0.08f), new Color(0.1f, 0.55f, 0.15f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.05f, 0.72f, -0.12f), Quaternion.Euler(45f, 90f, 0f), new Vector3(0.24f, 0.02f, 0.08f), new Color(0.1f, 0.55f, 0.15f));

                // Corn Ear 1 (Right side)
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0.08f, 0.43f, 0.05f), Quaternion.Euler(0f, 0f, 25f), new Vector3(0.05f, 0.12f, 0.05f), Color.yellow); // Yellow ear
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0.07f, 0.39f, 0.04f), Quaternion.Euler(0f, 0f, 25f), new Vector3(0.06f, 0.08f, 0.06f), new Color(0.15f, 0.6f, 0.2f)); // Green husk wrapping bottom
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.1f, 0.44f, 0.06f), Quaternion.Euler(0f, 0f, 40f), new Vector3(0.02f, 0.1f, 0.04f), new Color(0.15f, 0.6f, 0.2f)); // Peeling husk leaf 1
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.06f, 0.45f, 0.04f), Quaternion.Euler(0f, 0f, 10f), new Vector3(0.02f, 0.1f, 0.04f), new Color(0.15f, 0.6f, 0.2f)); // Peeling husk leaf 2

                // Corn Ear 2 (Left side)
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(-0.08f, 0.3f, -0.05f), Quaternion.Euler(0f, 0f, -25f), new Vector3(0.045f, 0.11f, 0.045f), Color.yellow);
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(-0.07f, 0.26f, -0.04f), Quaternion.Euler(0f, 0f, -25f), new Vector3(0.055f, 0.07f, 0.055f), new Color(0.15f, 0.6f, 0.2f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(-0.1f, 0.31f, -0.06f), Quaternion.Euler(0f, 0f, -40f), new Vector3(0.02f, 0.09f, 0.04f), new Color(0.15f, 0.6f, 0.2f));

                // Top Tassel
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0f, 0.92f, 0f), Quaternion.identity, new Vector3(0.03f, 0.05f, 0.03f), new Color(0.85f, 0.75f, 0.4f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(0f, 0.96f, 0f), Quaternion.Euler(0f, 45f, 0f), new Vector3(0.05f, 0.05f, 0.05f), new Color(0.85f, 0.75f, 0.4f));
                break;

            case CropShape.Pumpkin:
                // 南瓜 (Big squashed body with 4 ribs + curved stem + large ground leaf)
                // Main pumpkin body (Sphere)
                CreateCropPart(PrimitiveType.Sphere, new Vector3(0f, 0.2f, 0f), Quaternion.identity, new Vector3(0.55f, 0.4f, 0.55f), new Color(1f, 0.5f, 0f));
                
                // Ribs (Rotated Spheres to create pumpkin grooves)
                CreateCropPart(PrimitiveType.Sphere, new Vector3(0f, 0.2f, 0f), Quaternion.Euler(0f, 22.5f, 0f), new Vector3(0.56f, 0.39f, 0.51f), new Color(1f, 0.5f, 0f));
                CreateCropPart(PrimitiveType.Sphere, new Vector3(0f, 0.2f, 0f), Quaternion.Euler(0f, -22.5f, 0f), new Vector3(0.51f, 0.39f, 0.56f), new Color(1f, 0.5f, 0f));
                CreateCropPart(PrimitiveType.Sphere, new Vector3(0f, 0.2f, 0f), Quaternion.Euler(0f, 67.5f, 0f), new Vector3(0.56f, 0.39f, 0.51f), new Color(1f, 0.5f, 0f));
                CreateCropPart(PrimitiveType.Sphere, new Vector3(0f, 0.2f, 0f), Quaternion.Euler(0f, -67.5f, 0f), new Vector3(0.51f, 0.39f, 0.56f), new Color(1f, 0.5f, 0f));

                // Curved Stem
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0f, 0.42f, 0f), Quaternion.Euler(15f, 15f, 0f), new Vector3(0.04f, 0.05f, 0.04f), new Color(0.3f, 0.45f, 0.1f));
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0.02f, 0.45f, 0.02f), Quaternion.Euler(30f, 45f, 0f), new Vector3(0.03f, 0.04f, 0.03f), new Color(0.3f, 0.45f, 0.1f));

                // Big Ground Leaf next to pumpkin
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.28f, 0.05f, -0.2f), Quaternion.Euler(5f, 30f, 0f), new Vector3(0.25f, 0.02f, 0.25f), new Color(0.1f, 0.5f, 0.15f));
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0.16f, 0.08f, -0.1f), Quaternion.Euler(0f, 45f, 75f), new Vector3(0.02f, 0.12f, 0.02f), new Color(0.2f, 0.55f, 0.2f)); // leaf stalk
                break;

            case CropShape.Eggplant:
                // 茄子 (深紫色果實 + 綠色蒂頭 + 葉子)
                // 莖與蒂頭
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0f, 0.42f, 0f), Quaternion.identity, new Vector3(0.04f, 0.15f, 0.04f), new Color(0.12f, 0.5f, 0.18f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(0f, 0.35f, 0f), Quaternion.identity, new Vector3(0.16f, 0.05f, 0.16f), new Color(0.12f, 0.5f, 0.18f)); // 萼片
                
                // 紫色果實 (上窄下寬)
                CreateCropPart(PrimitiveType.Sphere, new Vector3(0f, 0.24f, 0f), Quaternion.identity, new Vector3(0.22f, 0.26f, 0.22f), new Color(0.35f, 0.12f, 0.52f));
                CreateCropPart(PrimitiveType.Sphere, new Vector3(0f, 0.12f, -0.04f), Quaternion.identity, new Vector3(0.26f, 0.28f, 0.26f), new Color(0.32f, 0.1f, 0.48f));
                
                // 綠色葉子
                CreateCropPart(PrimitiveType.Cube, new Vector3(-0.16f, 0.32f, 0.08f), Quaternion.Euler(20f, 45f, 15f), new Vector3(0.18f, 0.02f, 0.12f), new Color(0.12f, 0.45f, 0.18f));
                break;

            case CropShape.Sunflower:
                // 向日葵 (高綠莖 + 綠葉 + 巨大黃色花盤 + 棕色花心)
                // 高高綠莖
                CreateCropPart(PrimitiveType.Cylinder, new Vector3(0f, 0.5f, 0f), Quaternion.identity, new Vector3(0.06f, 0.5f, 0.06f), new Color(0.15f, 0.6f, 0.2f));
                
                // 側生大葉片
                CreateCropPart(PrimitiveType.Cube, new Vector3(0.15f, 0.45f, -0.05f), Quaternion.Euler(25f, -30f, 0f), new Vector3(0.22f, 0.02f, 0.14f), new Color(0.15f, 0.6f, 0.2f));
                CreateCropPart(PrimitiveType.Cube, new Vector3(-0.15f, 0.65f, 0.05f), Quaternion.Euler(-25f, 30f, 0f), new Vector3(0.22f, 0.02f, 0.14f), new Color(0.15f, 0.6f, 0.2f));
                
                // 巨大黃色花盤 (朝向前 +Z 方向)
                CreateCropPart(PrimitiveType.Cube, new Vector3(0f, 0.95f, 0.05f), Quaternion.Euler(15f, 0f, 0f), new Vector3(0.58f, 0.58f, 0.05f), Color.yellow);
                CreateCropPart(PrimitiveType.Cube, new Vector3(0f, 0.95f, 0.05f), Quaternion.Euler(15f, 0f, 45f), new Vector3(0.58f, 0.58f, 0.05f), Color.yellow); // 交叉呈現花瓣
                
                // 棕色花心 (朝前突出一點)
                CreateCropPart(PrimitiveType.Sphere, new Vector3(0f, 0.95f, 0.08f), Quaternion.Euler(15f, 0f, 0f), new Vector3(0.28f, 0.28f, 0.08f), new Color(0.32f, 0.18f, 0.08f));
                break;
        }
    }

    private void CreateCropPart(PrimitiveType type, Vector3 localPos, Quaternion localRot, Vector3 localScale, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        Collider col = go.GetComponent<Collider>();
        if (col != null) Destroy(col);
        
        go.transform.parent = cropVisual.transform;
        go.transform.localPosition = localPos;
        go.transform.localRotation = localRot;
        go.transform.localScale = localScale;
        
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.SetFloat("_Glossiness", 0f);
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
    }

    public void LoadPlotState(CropState cropState, int cropIdx, bool watered, float growTimer)
    {
        selectedCrop = cropIdx;
        state = cropState;
        timer = growTimer;
        isWatered = watered;

        if (state == CropState.Growing || state == CropState.Ready)
        {
            if (cropVisual != null)
            {
                GenerateCropVisuals(cropTypes[selectedCrop].cropShape);
                cropVisual.SetActive(true);
                
                float t = Mathf.Clamp01(timer / cropTypes[selectedCrop].growTime);
                Vector3 targetLocal = Vector3.Lerp(Vector3.one * 0.1f, cropTypes[selectedCrop].maxScale, t);
                Vector3 parentScale = transform.localScale;
                cropVisual.transform.localScale = new Vector3(
                    (targetLocal.x / parentScale.x) * 1.5f,
                    (targetLocal.y / parentScale.y) * 1.5f,
                    (targetLocal.z / parentScale.z) * 1.5f
                );
            }
        }
        else
        {
            if (cropVisual != null)
            {
                cropVisual.SetActive(false);
            }
        }

        if (isWatered)
        {
            SetPlotColor(ColWatered);
        }
        else
        {
            SetPlotColor(ColEmpty);
        }
    }

    public bool IsInsideGreenhouse()
    {
        if (TerrainGenerator.instance == null) return false;

        Vector3 pos = transform.position;
        Vector3 center = TerrainGenerator.instance.greenhouseCenter;
        float halfX = TerrainGenerator.instance.greenhouseSizeX / 2f;
        float halfZ = TerrainGenerator.instance.greenhouseSizeZ / 2f;

        // 判斷作物的 X 與 Z 座標是否落在溫室範圍內
        return (pos.x >= center.x - halfX && pos.x <= center.x + halfX &&
                pos.z >= center.z - halfZ && pos.z <= center.z + halfZ);
    }
}

using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    public static TerrainGenerator instance;

    [Header("溫室與地形範圍")]
    public int sizeX = 1600;          // 土地面積增加100倍 (160x160 -> 1600x1600)
    public int sizeZ = 1600;
    public float scale = 0.08f;       // Perlin 縮放，越小越平緩
    public float heightMult = 0f;    // 高度倍率（溫室內部地表改為完全平整）
    public float waterLevel = 0.5f;

    [Header("溫室設定")]
    public float greenhouseSizeX = 160f; // 溫室大小不變 (160x160)
    public float greenhouseSizeZ = 160f;
    public Vector3 greenhouseCenter = new Vector3(0f, 0f, 0f); // 溫室在土地上的任意位置

    [Header("溫室結構高度")]
    public float wallHeight = 6.875f;       // 溫室高度減半 (13.75 / 2 = 6.875)

    [Header("玩家出生點")]
    public Transform player;
    public float spawnHeightOffset = 2.5f;

    [Header("樹木材質 (若無則使用預設)")]
    public Material customTrunkMaterial;
    public Material customLeavesMaterial;

    private int offsetX, offsetZ;

    void Start()
    {
        instance = this;
        // 強制設定土地面積與溫室大小，防 Inspector 舊值覆寫
        sizeX = 1600;
        sizeZ = 1600;
        greenhouseSizeX = 80f;
        greenhouseSizeZ = 80f;

        // 尋找並停用舊的平鋪地面 Ground
        GameObject oldGround = GameObject.Find("Ground");
        if (oldGround != null)
        {
            oldGround.SetActive(false);
        }

        // 自動尋找 Player 物件，以防 Inspector 中沒有拖入
        if (player == null)
        {
            GameObject playerGo = GameObject.Find("BlockPlayer");
            if (playerGo != null)
            {
                player = playerGo.transform;
            }
        }

        offsetX = Random.Range(0, 10000);
        offsetZ = Random.Range(0, 10000);

        GenerateSmoothTerrain();
        BuildGreenhouseStructure();
        BuildInvisibleBoundaries();
        GenerateVillage();

        // 移動玩家到溫室走道中央上方
        if (player != null)
        {
            float topY = GetHeight(greenhouseCenter.x, greenhouseCenter.z) + spawnHeightOffset;
            player.position = new Vector3(greenhouseCenter.x, topY, greenhouseCenter.z);
            var rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            Physics.SyncTransforms();
        }
    }

    public float GetHeight(float x, float z)
    {
        // 將世界坐標轉回 Perlin 噪聲的採樣位置
        float nx = (x + sizeX / 2f + offsetX) * scale;
        float nz = (z + sizeZ / 2f + offsetZ) * scale;

        // 多層 Perlin 疊加，模擬真實地形
        float h = Mathf.PerlinNoise(nx, nz) * 1.0f
                + Mathf.PerlinNoise(nx * 2f, nz * 2f) * 0.5f
                + Mathf.PerlinNoise(nx * 4f, nz * 4f) * 0.25f;
        h /= 1.75f;
        return h * heightMult;
    }

    void GenerateSmoothTerrain()
    {
        GameObject terrainGo = new GameObject("TerrainMesh");
        MeshFilter meshFilter = terrainGo.AddComponent<MeshFilter>();
        MeshRenderer meshRenderer = terrainGo.AddComponent<MeshRenderer>();
        MeshCollider meshCollider = terrainGo.AddComponent<MeshCollider>();

        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.name = "GeneratedTerrain";

        // 用較低的頂點密度（每 10 單位一個頂點），以防 1600x1600 頂點過多造成卡頓
        float stepX = 10f;
        float stepZ = 10f;
        int segmentsX = Mathf.RoundToInt(sizeX / stepX);
        int segmentsZ = Mathf.RoundToInt(sizeZ / stepZ);

        int vertCountX = segmentsX + 1;
        int vertCountZ = segmentsZ + 1;
        Vector3[] vertices = new Vector3[vertCountX * vertCountZ];
        Vector2[] uvs = new Vector2[vertCountX * vertCountZ];

        // 1. 生成頂點與 UV
        for (int z = 0; z < vertCountZ; z++)
        {
            for (int x = 0; x < vertCountX; x++)
            {
                float posX = x * stepX - sizeX / 2f;
                float posZ = z * stepZ - sizeZ / 2f;
                float posY = GetHeight(posX, posZ);

                int index = z * vertCountX + x;
                vertices[index] = new Vector3(posX, posY, posZ);
                uvs[index] = new Vector2((float)x / segmentsX, (float)z / segmentsZ);
            }
        }

        // 2. 生成三角形索引
        int[] triangles = new int[segmentsX * segmentsZ * 6];
        int tIndex = 0;
        for (int z = 0; z < segmentsZ; z++)
        {
            for (int x = 0; x < segmentsX; x++)
            {
                int vert0 = z * vertCountX + x;
                int vert1 = z * vertCountX + (x + 1);
                int vert2 = (z + 1) * vertCountX + x;
                int vert3 = (z + 1) * vertCountX + (x + 1);

                // 三角形 1
                triangles[tIndex++] = vert0;
                triangles[tIndex++] = vert2;
                triangles[tIndex++] = vert1;

                // 三角形 2
                triangles[tIndex++] = vert1;
                triangles[tIndex++] = vert2;
                triangles[tIndex++] = vert3;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        meshFilter.mesh = mesh;
        meshCollider.sharedMesh = mesh;

        // 3. 生成精美的地形貼圖 (Colormap + 走道)
        int texWidth = 512;
        int texHeight = 512;
        Texture2D colormap = new Texture2D(texWidth, texHeight);
        colormap.wrapMode = TextureWrapMode.Clamp;
        colormap.filterMode = FilterMode.Bilinear;

        for (int py = 0; py < texHeight; py++)
        {
            for (int px = 0; px < texWidth; px++)
            {
                float posX = (px / (float)texWidth) * sizeX - sizeX / 2f;
                float posZ = (py / (float)texHeight) * sizeZ - sizeZ / 2f;
                colormap.SetPixel(px, py, GetColor(posX, posZ));
            }
        }
        colormap.Apply();

        Material mat = new Material(Shader.Find("Standard"));
        mat.mainTexture = colormap;
        // 降低光滑度，使地面看起來像粗糙的土地
        meshRenderer.material = mat;
    }

    Color GetColor(float x, float z)
    {
        // 整塊地變為綠色草地
        float h = GetHeight(x, z);
        float t = heightMult > 0f ? Mathf.Clamp01(h / heightMult) : 0f;
        // 使用翠綠色與草綠色混色，使草地看起來更生動真實
        float noise = Mathf.PerlinNoise(x * 0.15f, z * 0.15f);
        return Color.Lerp(new Color(0.32f, 0.58f, 0.22f), new Color(0.24f, 0.48f, 0.15f), noise);
    }

    void BuildGreenhouseStructure()
    {
        GameObject root = new GameObject("GreenhouseStructure");

        // 玻璃與金屬框材質
        Material glassMat = new Material(Shader.Find("Standard"));
        glassMat.SetFloat("_Mode", 3); // 透明模式 (Transparent)
        glassMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        glassMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        glassMat.SetInt("_ZWrite", 0);
        glassMat.DisableKeyword("_ALPHATEST_ON");
        glassMat.EnableKeyword("_ALPHABLEND_ON");
        glassMat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        glassMat.renderQueue = 3000;
        glassMat.color = new Color(0.4f, 0.75f, 0.95f, 0.18f); // 淺藍色半透明玻璃
        glassMat.SetFloat("_Glossiness", 0.95f); // 亮面反射高

        Material frameMat = new Material(Shader.Find("Standard"));
        frameMat.color = new Color(0.15f, 0.15f, 0.15f); // 深色金屬鋼構件
        frameMat.SetFloat("_Glossiness", 0.1f);

        float hHalf = greenhouseSizeX / 2f;
        float dHalf = greenhouseSizeZ / 2f;

        // 柱子與牆板間隔（4倍寬度）
        float spacing = 20f;

        // 1. 生成 X 牆面與支撐柱 (Z = -dHalf 與 Z = dHalf)
        for (float x = -hHalf; x <= hHalf; x += spacing)
        {
            // 如果是在中央門的範圍 (x = 0)，我們跳過一般的垂直鋼柱
            if (Mathf.Abs(x) < 0.1f)
            {
                continue;
            }

            // 垂直鋼柱
            CreatePillar(greenhouseCenter + new Vector3(x, wallHeight / 2f, -dHalf), new Vector3(0.72f, wallHeight, 0.72f), frameMat, root.transform);
            CreatePillar(greenhouseCenter + new Vector3(x, wallHeight / 2f, dHalf), new Vector3(0.72f, wallHeight, 0.72f), frameMat, root.transform);

            // 玻璃帷幕
            if (x < hHalf)
            {
                if (x == -20f)
                {
                    // 左側玻璃帷幕 (寬度 17.5f, 中心在 -11.25f)
                    CreatePanel(greenhouseCenter + new Vector3(-11.25f, wallHeight / 2f, -dHalf), new Vector3(17.5f - 0.72f, wallHeight, 0.2f), glassMat, root.transform);
                    CreatePanel(greenhouseCenter + new Vector3(-11.25f, wallHeight / 2f, dHalf), new Vector3(17.5f - 0.72f, wallHeight, 0.2f), glassMat, root.transform);

                    // 右側玻璃帷幕 (寬度 17.5f, 中心在 11.25f)
                    CreatePanel(greenhouseCenter + new Vector3(11.25f, wallHeight / 2f, -dHalf), new Vector3(17.5f - 0.72f, wallHeight, 0.2f), glassMat, root.transform);
                    CreatePanel(greenhouseCenter + new Vector3(11.25f, wallHeight / 2f, dHalf), new Vector3(17.5f - 0.72f, wallHeight, 0.2f), glassMat, root.transform);

                    // 在 Z = -dHalf 和 Z = dHalf 建立門
                    BuildDoorAt(greenhouseCenter + new Vector3(0f, 0f, -dHalf), frameMat, glassMat, root.transform, false);
                    BuildDoorAt(greenhouseCenter + new Vector3(0f, 0f, dHalf), frameMat, glassMat, root.transform, false);
                }
                else if (x == 0f)
                {
                    // x == 0f 的區間 (0 到 20) 已在上面處理，直接 skip
                    continue;
                }
                else
                {
                    // 一般玻璃帷幕
                    CreatePanel(greenhouseCenter + new Vector3(x + spacing/2f, wallHeight / 2f, -dHalf), new Vector3(spacing, wallHeight, 0.2f), glassMat, root.transform);
                    CreatePanel(greenhouseCenter + new Vector3(x + spacing/2f, wallHeight / 2f, dHalf), new Vector3(spacing, wallHeight, 0.2f), glassMat, root.transform);
                }
            }
        }

        // 2. 生成 Z 牆面與支撐柱 (X = -hHalf 與 X = hHalf)
        for (float z = -dHalf; z <= dHalf; z += spacing)
        {
            // 垂直鋼柱
            CreatePillar(greenhouseCenter + new Vector3(-hHalf, wallHeight / 2f, z), new Vector3(0.72f, wallHeight, 0.72f), frameMat, root.transform);
            CreatePillar(greenhouseCenter + new Vector3(hHalf, wallHeight / 2f, z), new Vector3(0.72f, wallHeight, 0.72f), frameMat, root.transform);

            // 玻璃帷幕
            if (z < dHalf)
            {
                CreatePanel(greenhouseCenter + new Vector3(-hHalf, wallHeight / 2f, z + spacing/2f), new Vector3(0.2f, wallHeight, spacing), glassMat, root.transform);
                CreatePanel(greenhouseCenter + new Vector3(hHalf, wallHeight / 2f, z + spacing/2f), new Vector3(0.2f, wallHeight, spacing), glassMat, root.transform);
            }
        }

        // 3. 生成平整的格子狀屋頂 (Flat Grid Roof at Y = wallHeight)
        // 沿 Z 軸的橫樑 (X 方向架設)
        for (float x = -hHalf; x <= hHalf; x += spacing)
        {
            CreatePillar(greenhouseCenter + new Vector3(x, wallHeight, 0f), new Vector3(0.72f, 0.72f, greenhouseSizeZ), frameMat, root.transform);
        }
        // 沿 X 軸的橫樑 (Z 方向架設)
        for (float z = -dHalf; z <= dHalf; z += spacing)
        {
            CreatePillar(greenhouseCenter + new Vector3(0f, wallHeight, z), new Vector3(greenhouseSizeX, 0.72f, 0.72f), frameMat, root.transform);
        }
        // 屋頂平鋪玻璃面板 (每個網格內鋪設一塊)
        for (float x = -hHalf; x < hHalf; x += spacing)
        {
            for (float z = -dHalf; z < dHalf; z += spacing)
            {
                CreatePanel(greenhouseCenter + new Vector3(x + spacing/2f, wallHeight, z + spacing/2f), new Vector3(spacing - 0.72f, 0.12f, spacing - 0.72f), glassMat, root.transform);
            }
        }
    }

    void BuildDoorAt(Vector3 wallCenterPos, Material frameMat, Material glassMat, Transform parent, bool rotate90)
    {
        float doorWidth = 5f;
        float doorHeight = 4.5f;

        Vector3 leftPostPos = wallCenterPos + (rotate90 ? new Vector3(0f, 0f, -doorWidth / 2f) : new Vector3(-doorWidth / 2f, 0f, 0f));
        Vector3 rightPostPos = wallCenterPos + (rotate90 ? new Vector3(0f, 0f, doorWidth / 2f) : new Vector3(doorWidth / 2f, 0f, 0f));

        CreatePillar(leftPostPos + new Vector3(0f, doorHeight / 2f, 0f), new Vector3(0.72f, doorHeight, 0.72f), frameMat, parent);
        CreatePillar(rightPostPos + new Vector3(0f, doorHeight / 2f, 0f), new Vector3(0.72f, doorHeight, 0.72f), frameMat, parent);

        CreatePillar(wallCenterPos + new Vector3(0f, doorHeight, 0f), rotate90 ? new Vector3(0.72f, 0.72f, doorWidth) : new Vector3(doorWidth, 0.72f, 0.72f), frameMat, parent);

        float upperPanelHeight = wallHeight - doorHeight;
        float upperPanelCenterY = doorHeight + upperPanelHeight / 2f;
        CreatePanel(wallCenterPos + new Vector3(0f, upperPanelCenterY, 0f), rotate90 ? new Vector3(0.2f, upperPanelHeight, doorWidth - 0.72f) : new Vector3(doorWidth - 0.72f, upperPanelHeight, 0.2f), glassMat, parent);

        float doorPanelWidth = doorWidth / 2f;
        if (rotate90)
        {
            CreateDoorVisuals(leftPostPos, doorPanelWidth, doorHeight, -90f, true, frameMat, glassMat, parent, true);
            CreateDoorVisuals(rightPostPos, doorPanelWidth, doorHeight, 90f, false, frameMat, glassMat, parent, true);
        }
        else
        {
            CreateDoorVisuals(leftPostPos, doorPanelWidth, doorHeight, -90f, true, frameMat, glassMat, parent, false);
            CreateDoorVisuals(rightPostPos, doorPanelWidth, doorHeight, 90f, false, frameMat, glassMat, parent, false);
        }
    }

    void CreateDoorVisuals(Vector3 pivotPos, float width, float height, float openAngleOffset, bool hingeOnLeft, Material frameMat, Material glassMat, Transform parent, bool rotate90)
    {
        GameObject doorPivot = new GameObject("Door_Pivot");
        doorPivot.transform.parent = parent;
        doorPivot.transform.position = pivotPos;
        
        float closedAngle = rotate90 ? 90f : 0f;
        doorPivot.transform.rotation = Quaternion.Euler(0f, closedAngle, 0f);

        float offsetX = hingeOnLeft ? (width / 2f) : (-width / 2f);

        GameObject doorPanel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        // 保留 BoxCollider 作為實體邊界，門開啟時碰撞體會跟著旋轉避開
        doorPanel.name = "Door_Panel";
        doorPanel.transform.parent = doorPivot.transform;
        doorPanel.transform.localPosition = new Vector3(offsetX, height / 2f, 0f);
        doorPanel.transform.localRotation = Quaternion.identity; // 確保與旋轉門軸對齊
        doorPanel.transform.localScale = new Vector3(width, height, 0.1f);
        doorPanel.GetComponent<MeshRenderer>().material = glassMat;

        CreateChildPart(PrimitiveType.Cube, new Vector3(offsetX, height - 0.05f, 0f), new Vector3(width, 0.15f, 0.2f), doorPivot.transform, frameMat);
        CreateChildPart(PrimitiveType.Cube, new Vector3(offsetX, 0.05f, 0f), new Vector3(width, 0.15f, 0.2f), doorPivot.transform, frameMat);
        CreateChildPart(PrimitiveType.Cube, new Vector3(hingeOnLeft ? 0.05f : -width + 0.05f, height / 2f, 0f), new Vector3(0.15f, height, 0.2f), doorPivot.transform, frameMat);
        CreateChildPart(PrimitiveType.Cube, new Vector3(hingeOnLeft ? width - 0.05f : -0.05f, height / 2f, 0f), new Vector3(0.15f, height, 0.2f), doorPivot.transform, frameMat);

        // 新增自動門控制元件
        AutomaticDoor autoDoor = doorPivot.AddComponent<AutomaticDoor>();
        autoDoor.Setup(closedAngle, closedAngle + openAngleOffset);
    }

    void CreateChildPart(PrimitiveType type, Vector3 localPos, Vector3 scale, Transform parent, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        Destroy(part.GetComponent<Collider>());
        part.transform.parent = parent;
        part.transform.localPosition = localPos;
        part.transform.localRotation = Quaternion.identity; // 確保本地旋轉對齊，避免偏轉變形
        part.transform.localScale = scale;
        part.GetComponent<MeshRenderer>().material = mat;
    }

    void CreatePillar(Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(pillar.GetComponent<Collider>()); // 骨架不需要碰撞
        pillar.name = "Frame_Pillar";
        pillar.transform.parent = parent;
        pillar.transform.position = pos;
        pillar.transform.localScale = scale;
        pillar.GetComponent<MeshRenderer>().material = mat;
    }

    void CreatePanel(Vector3 pos, Vector3 scale, Material mat, Transform parent)
    {
        GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        // 玻璃面板保留 BoxCollider 作為邊界阻擋玩家
        panel.name = "Glass_Panel";
        panel.transform.parent = parent;
        panel.transform.position = pos;
        panel.transform.localScale = scale;
        panel.GetComponent<MeshRenderer>().material = mat;
    }

    void BuildInvisibleBoundaries()
    {
        // 建立透明邊界牆，設定在距離邊緣 100 單位處 (也就是 X/Z = -700 與 700)
        float wallDistance = 700f;
        float wallHeight = 200f;
        float wallThickness = 2f;
        
        GameObject boundariesRoot = new GameObject("Invisible_Boundaries");
        boundariesRoot.transform.parent = this.transform;

        // 1. 左邊界牆 (X = -700)
        CreateBoundaryWall("Wall_Left", 
            new Vector3(-wallDistance, wallHeight / 2f, 0f), 
            new Vector3(wallThickness, wallHeight, wallDistance * 2f), 
            boundariesRoot.transform);

        // 2. 右邊界牆 (X = 700)
        CreateBoundaryWall("Wall_Right", 
            new Vector3(wallDistance, wallHeight / 2f, 0f), 
            new Vector3(wallThickness, wallHeight, wallDistance * 2f), 
            boundariesRoot.transform);

        // 3. 前邊界牆 (Z = 700)
        CreateBoundaryWall("Wall_Forward", 
            new Vector3(0f, wallHeight / 2f, wallDistance), 
            new Vector3(wallDistance * 2f, wallHeight, wallThickness), 
            boundariesRoot.transform);

        // 4. 後邊界牆 (Z = -700)
        CreateBoundaryWall("Wall_Back", 
            new Vector3(0f, wallHeight / 2f, -wallDistance), 
            new Vector3(wallDistance * 2f, wallHeight, wallThickness), 
            boundariesRoot.transform);
    }

    void CreateBoundaryWall(string wallName, Vector3 position, Vector3 scale, Transform parent)
    {
        GameObject wall = new GameObject(wallName);
        wall.transform.parent = parent;
        wall.transform.position = position;
        wall.transform.localScale = scale;

        // 加入 BoxCollider 用來實體阻擋玩家
        BoxCollider collider = wall.AddComponent<BoxCollider>();
        // 確保不是 Trigger，以發揮物理碰撞阻擋效果
        collider.isTrigger = false;

        // 掛載碰撞警告提示元件
        wall.AddComponent<BoundaryAlert>();
    }

    void GenerateVillage()
    {
        // 建立村莊根物件
        GameObject villageRoot = new GameObject("Village");
        villageRoot.transform.parent = this.transform;

        // 1. 建立鋪石主道路 (從溫室門 Z = -40 開始往南延伸到 Z = -120)
        Material roadMat = new Material(Shader.Find("Standard"));
        roadMat.color = new Color(0.4f, 0.4f, 0.42f); // 石灰色
        roadMat.SetFloat("_Glossiness", 0f);

        // 主路
        GameObject mainRoad = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mainRoad.name = "MainRoad";
        mainRoad.transform.parent = villageRoot.transform;
        mainRoad.transform.position = new Vector3(0f, 0.01f, -80f);
        mainRoad.transform.localScale = new Vector3(6f, 0.05f, 80f); // 寬 6 單位，長 80 單位
        mainRoad.GetComponent<MeshRenderer>().material = roadMat;

        // 2. 建立四棟中空小房子，分列道路兩側
        // 準備房子材質
        Material wallMat1 = new Material(Shader.Find("Standard"));
        wallMat1.color = new Color(0.6f, 0.45f, 0.3f); // 小木屋木牆色
        Material wallMat2 = new Material(Shader.Find("Standard"));
        wallMat2.color = new Color(0.85f, 0.85f, 0.85f); // 現代白色
        Material wallMat3 = new Material(Shader.Find("Standard"));
        wallMat3.color = new Color(0.8f, 0.25f, 0.2f); // 紅色穀倉牆

        Material roofMatRed = new Material(Shader.Find("Standard"));
        roofMatRed.color = new Color(0.7f, 0.15f, 0.1f); // 紅瓦
        Material roofMatDark = new Material(Shader.Find("Standard"));
        roofMatDark.color = new Color(0.2f, 0.2f, 0.22f); // 深色屋頂

        Material doorMat = new Material(Shader.Find("Standard"));
        doorMat.color = new Color(0.4f, 0.25f, 0.15f);

        Material windowMat = new Material(Shader.Find("Standard"));
        windowMat.color = new Color(0.6f, 0.85f, 0.9f, 0.5f);
        windowMat.SetFloat("_Mode", 3f); // Transparent
        windowMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        windowMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        windowMat.SetInt("_ZWrite", 0);
        windowMat.DisableKeyword("_ALPHATEST_ON");
        windowMat.EnableKeyword("_ALPHABLEND_ON");
        windowMat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        windowMat.renderQueue = 3000;

        // 房子 1：左側 -60，木屋
        GameObject house1 = new GameObject("VillageHouse_Cabin1");
        house1.transform.parent = villageRoot.transform;
        house1.transform.position = new Vector3(-12f, 0f, -60f);
        house1.transform.rotation = Quaternion.Euler(0f, 90f, 0f); // 朝東面向道路
        HouseBuilder.BuildCozyHouse(house1, 0, wallMat1, roofMatRed, doorMat, windowMat);

        // 房子 2：右側 -60，Lowpoly Bakers House
        GameObject house2 = new GameObject("VillageHouse_Baker");
        house2.transform.parent = villageRoot.transform;
        house2.transform.position = new Vector3(12f, 0f, -58.2f);
        house2.transform.rotation = Quaternion.Euler(0f, -90f, 0f); // 朝西面向道路
        GameObject bakerPrefab = null;
        #if UNITY_EDITOR
        bakerPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LowpolyBakersHouse/Prefabs/Baker_house.prefab");
        #endif
        if (bakerPrefab != null)
        {
            GameObject bakerInst = Instantiate(bakerPrefab, house2.transform);
            bakerInst.name = "BakersHouse_Visual";
            bakerInst.transform.localPosition = Vector3.zero;
            bakerInst.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            bakerInst.transform.localScale = Vector3.one;
        }
        else
        {
            HouseBuilder.BuildCozyHouse(house2, 1, wallMat2, roofMatDark, doorMat, windowMat);
        }

        // 房子 3：左側 -95，紅色穀倉
        GameObject house3 = new GameObject("VillageHouse_Barn");
        house3.transform.parent = villageRoot.transform;
        house3.transform.position = new Vector3(-12f, 0f, -95f);
        house3.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        HouseBuilder.BuildCozyHouse(house3, 2, wallMat3, roofMatRed, doorMat, windowMat);

        // 房子 4：右側 -95，木屋
        GameObject house4 = new GameObject("VillageHouse_Cabin2");
        house4.transform.parent = villageRoot.transform;
        house4.transform.position = new Vector3(12f, 0f, -95f);
        house4.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
        HouseBuilder.BuildCozyHouse(house4, 0, wallMat1, roofMatRed, doorMat, windowMat);

        // 3. 建立連線小路 (支路) - 完美配合 8x8 大小的房屋，消除間隙
        CreateBranchRoad(new Vector3(-5.5f, 0.015f, -60f), new Vector3(5f, 0.05f, 3f), villageRoot.transform, roadMat);
        CreateBranchRoad(new Vector3(5.5f, 0.015f, -60f), new Vector3(5f, 0.05f, 3f), villageRoot.transform, roadMat);
        CreateBranchRoad(new Vector3(-5.5f, 0.015f, -95f), new Vector3(5f, 0.05f, 3f), villageRoot.transform, roadMat);
        CreateBranchRoad(new Vector3(5.5f, 0.015f, -95f), new Vector3(5f, 0.05f, 3f), villageRoot.transform, roadMat);

        // 4. 豐富街景裝飾 (樹木、街燈、草堆、圍欄)
        // 樹木材質
        Material leavesMat = customLeavesMaterial != null ? customLeavesMaterial : new Material(Shader.Find("Standard"));
        if (customLeavesMaterial == null)
        {
            leavesMat.color = new Color(0.15f, 0.5f, 0.2f);
            leavesMat.SetFloat("_Glossiness", 0f);
        }
        Material trunkMat = customTrunkMaterial != null ? customTrunkMaterial : new Material(Shader.Find("Standard"));
        if (customTrunkMaterial == null)
        {
            trunkMat.color = new Color(0.4f, 0.25f, 0.1f);
            trunkMat.SetFloat("_Glossiness", 0f);
        }

        // 街燈發光材質
        Material lightGlowMat = new Material(Shader.Find("Standard"));
        lightGlowMat.color = new Color(1.0f, 0.9f, 0.5f);
        lightGlowMat.EnableKeyword("_EMISSION");
        lightGlowMat.SetColor("_EmissionColor", new Color(0.6f, 0.5f, 0.2f));

        // 擺放一些綠意樹木在道路旁與房屋間
        Vector3[] treePositions = {
            new Vector3(-7f, 0f, -50f),
            new Vector3(7f, 0f, -50f),
            new Vector3(-7f, 0f, -75f),
            new Vector3(7f, 0f, -75f),
            new Vector3(-7f, 0f, -108f),
            new Vector3(7f, 0f, -108f),
            new Vector3(-18f, 0f, -78f),
            new Vector3(18f, 0f, -78f)
        };
        foreach (var pos in treePositions)
        {
            CreateVillageTree(pos, villageRoot.transform, trunkMat, leavesMat);
        }

        // 擺放村莊街燈 (含點光源)
        Vector3[] lampPositions = {
            new Vector3(-3.5f, 0f, -55f),
            new Vector3(3.5f, 0f, -70f),
            new Vector3(-3.5f, 0f, -85f),
            new Vector3(3.5f, 0f, -100f)
        };
        foreach (var pos in lampPositions)
        {
            CreateVillageStreetLamp(pos, villageRoot.transform, trunkMat, lightGlowMat);
        }

        // 擺放一些麥草堆 (Hay Bales) 增添農田風情
        Material hayMat = new Material(Shader.Find("Standard"));
        hayMat.color = new Color(0.85f, 0.72f, 0.3f); // 稻草金黃色
        hayMat.SetFloat("_Glossiness", 0f);

        Vector3[] hayPositions = {
            new Vector3(-6f, 0.5f, -67f),
            new Vector3(6f, 0.5f, -88f),
            new Vector3(-17f, 0.5f, -58f),
            new Vector3(17f, 0.5f, -97f)
        };
        foreach (var pos in hayPositions)
        {
            CreateHayBale(pos, villageRoot.transform, hayMat);
        }

        // 在道路外圍加一些裝飾性圍欄
        Material fenceMat = new Material(Shader.Find("Standard"));
        fenceMat.color = new Color(0.48f, 0.35f, 0.22f);
        fenceMat.SetFloat("_Glossiness", 0f);

        // 左邊界圍欄防線
        for (float z = -45f; z >= -115f; z -= 8f)
        {
            if (Mathf.Abs(z - (-60f)) < 6f || Mathf.Abs(z - (-95f)) < 6f) continue; // 留出路口
            CreateVillageFence(new Vector3(-4.5f, 0.5f, z), villageRoot.transform, fenceMat);
            CreateVillageFence(new Vector3(4.5f, 0.5f, z), villageRoot.transform, fenceMat);
        }
    }

    void CreateBranchRoad(Vector3 pos, Vector3 scale, Transform parent, Material mat)
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "BranchRoad";
        road.transform.parent = parent;
        road.transform.position = pos;
        road.transform.localScale = scale;
        road.GetComponent<MeshRenderer>().material = mat;
    }

    void CreateVillageTree(Vector3 pos, Transform parent, Material trunkMat, Material leavesMat)
    {
        GameObject prefab = null;
        #if UNITY_EDITOR
        prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ALP_Assets/Big Oak Tree FREE/Prefabs/OakBigTree01_pr.prefab");
        #endif

        if (prefab != null)
        {
            GameObject treeInstance = Instantiate(prefab, pos, Quaternion.identity, parent);
            treeInstance.name = "BigOakTree";
            
            // 由於原 Prefab 非常大 (高約 38 單位)，將其縮放到約 0.23 到 0.3 的比例以契合村莊比例
            float randomScale = Random.Range(0.23f, 0.3f);
            treeInstance.transform.localScale = new Vector3(randomScale, randomScale, randomScale);
            
            // 隨機旋轉 Y 軸，增加自然風貌
            treeInstance.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            return;
        }

        GameObject tree = new GameObject("VillageTree");
        tree.transform.parent = parent;
        tree.transform.position = pos;

        // 1. 建立樹幹與斜向分支，增添生動細節
        // 主樹幹下段 (Cylinder)
        GameObject trunkBase = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Object.Destroy(trunkBase.GetComponent<Collider>());
        trunkBase.transform.parent = tree.transform;
        trunkBase.transform.localPosition = new Vector3(0f, 0.75f, 0f);
        trunkBase.transform.localScale = new Vector3(0.5f, 0.75f, 0.5f);
        trunkBase.GetComponent<MeshRenderer>().material = trunkMat;

        // 主樹幹上段
        GameObject trunkMid = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Object.Destroy(trunkMid.GetComponent<Collider>());
        trunkMid.transform.parent = tree.transform;
        trunkMid.transform.localPosition = new Vector3(0f, 2.0f, 0f);
        trunkMid.transform.localScale = new Vector3(0.38f, 0.75f, 0.38f);
        trunkMid.GetComponent<MeshRenderer>().material = trunkMat;

        // 斜向小樹枝 1
        GameObject branch1 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Object.Destroy(branch1.GetComponent<Collider>());
        branch1.transform.parent = tree.transform;
        branch1.transform.localPosition = new Vector3(-0.3f, 2.3f, 0.2f);
        branch1.transform.localRotation = Quaternion.Euler(0f, 25f, 35f);
        branch1.transform.localScale = new Vector3(0.16f, 0.5f, 0.16f);
        branch1.GetComponent<MeshRenderer>().material = trunkMat;

        // 斜向小樹枝 2
        GameObject branch2 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Object.Destroy(branch2.GetComponent<Collider>());
        branch2.transform.parent = tree.transform;
        branch2.transform.localPosition = new Vector3(0.3f, 2.6f, -0.2f);
        branch2.transform.localRotation = Quaternion.Euler(0f, -25f, -35f);
        branch2.transform.localScale = new Vector3(0.14f, 0.4f, 0.14f);
        branch2.GetComponent<MeshRenderer>().material = trunkMat;

        // 2. 建立不同層次與色澤的樹葉群落 (Foliage Clusters)
        // 樹葉材質陰影層次
        Material leavesDark = new Material(leavesMat);
        leavesDark.color = new Color(leavesMat.color.r * 0.8f, leavesMat.color.g * 0.8f, leavesMat.color.b * 0.8f);
        
        Material leavesLight = new Material(leavesMat);
        leavesLight.color = new Color(Mathf.Min(leavesMat.color.r * 1.25f, 1f), Mathf.Min(leavesMat.color.g * 1.2f, 1f), Mathf.Min(leavesMat.color.b * 1.25f, 1f));

        // 中央大葉塊 (Cube)
        GameObject leavesCenter = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(leavesCenter.GetComponent<Collider>());
        leavesCenter.transform.parent = tree.transform;
        leavesCenter.transform.localPosition = new Vector3(0f, 3.4f, 0f);
        leavesCenter.transform.localScale = new Vector3(2.3f, 1.8f, 2.3f);
        leavesCenter.GetComponent<MeshRenderer>().material = leavesMat;

        // 左側葉群
        GameObject leavesLeft = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(leavesLeft.GetComponent<Collider>());
        leavesLeft.transform.parent = tree.transform;
        leavesLeft.transform.localPosition = new Vector3(-0.9f, 3.1f, 0.1f);
        leavesLeft.transform.localScale = new Vector3(1.4f, 1.3f, 1.4f);
        leavesLeft.GetComponent<MeshRenderer>().material = leavesDark;

        // 右側葉群
        GameObject leavesRight = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(leavesRight.GetComponent<Collider>());
        leavesRight.transform.parent = tree.transform;
        leavesRight.transform.localPosition = new Vector3(0.9f, 3.2f, -0.1f);
        leavesRight.transform.localScale = new Vector3(1.3f, 1.4f, 1.3f);
        leavesRight.GetComponent<MeshRenderer>().material = leavesLight;

        // 前側葉群
        GameObject leavesFront = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(leavesFront.GetComponent<Collider>());
        leavesFront.transform.parent = tree.transform;
        leavesFront.transform.localPosition = new Vector3(0.1f, 3.0f, 0.9f);
        leavesFront.transform.localScale = new Vector3(1.4f, 1.2f, 1.4f);
        leavesFront.GetComponent<MeshRenderer>().material = leavesDark;

        // 後側葉群
        GameObject leavesBack = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(leavesBack.GetComponent<Collider>());
        leavesBack.transform.parent = tree.transform;
        leavesBack.transform.localPosition = new Vector3(-0.1f, 3.3f, -0.9f);
        leavesBack.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
        leavesBack.GetComponent<MeshRenderer>().material = leavesMat;

        // 頂部中葉群
        GameObject leavesTop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(leavesTop.GetComponent<Collider>());
        leavesTop.transform.parent = tree.transform;
        leavesTop.transform.localPosition = new Vector3(0f, 4.6f, 0f);
        leavesTop.transform.localScale = new Vector3(1.6f, 1.2f, 1.6f);
        leavesTop.GetComponent<MeshRenderer>().material = leavesLight;

        // 最頂部小葉群
        GameObject leavesPeak = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(leavesPeak.GetComponent<Collider>());
        leavesPeak.transform.parent = tree.transform;
        leavesPeak.transform.localPosition = new Vector3(0f, 5.4f, 0f);
        leavesPeak.transform.localScale = new Vector3(1.0f, 0.8f, 1.0f);
        leavesPeak.GetComponent<MeshRenderer>().material = leavesLight;
    }

    void CreateVillageStreetLamp(Vector3 pos, Transform parent, Material poleMat, Material lightMat)
    {
        GameObject lamp = new GameObject("StreetLamp");
        lamp.transform.parent = parent;
        lamp.transform.position = pos;

        // 燈杆 (Cylinder)
        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Object.Destroy(pole.GetComponent<Collider>());
        pole.transform.parent = lamp.transform;
        pole.transform.localPosition = new Vector3(0f, 2f, 0f);
        pole.transform.localScale = new Vector3(0.15f, 2f, 0.15f);
        pole.GetComponent<MeshRenderer>().material = poleMat;

        // 橫懸臂 (Cube)
        GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(arm.GetComponent<Collider>());
        arm.transform.parent = lamp.transform;
        arm.transform.localPosition = new Vector3(0.4f, 3.9f, 0f);
        arm.transform.localScale = new Vector3(1.0f, 0.15f, 0.15f);
        arm.GetComponent<MeshRenderer>().material = poleMat;

        // 燈頭/燈罩 (Cube)
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.Destroy(head.GetComponent<Collider>());
        head.transform.parent = lamp.transform;
        head.transform.localPosition = new Vector3(0.8f, 3.7f, 0f);
        head.transform.localScale = new Vector3(0.4f, 0.3f, 0.4f);
        head.GetComponent<MeshRenderer>().material = lightMat;

        // 點光源 (Point Light)
        GameObject lightGo = new GameObject("LampLight");
        lightGo.transform.parent = lamp.transform;
        lightGo.transform.localPosition = new Vector3(0.8f, 3.4f, 0f);
        Light lightComp = lightGo.AddComponent<Light>();
        lightComp.type = LightType.Point;
        lightComp.range = 15f;
        lightComp.intensity = 2.0f;
        lightComp.color = new Color(1f, 0.85f, 0.6f); // 溫暖澄光
        lightComp.shadows = LightShadows.None;
    }

    void CreateHayBale(Vector3 pos, Transform parent, Material hayMat)
    {
        GameObject bale = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bale.name = "HayBale";
        bale.transform.parent = parent;
        bale.transform.position = pos;
        bale.transform.localScale = new Vector3(1.2f, 0.8f, 1.2f);
        bale.transform.rotation = Quaternion.Euler(0f, Random.Range(0, 360), 90f); // 側躺的乾草捆
        bale.GetComponent<MeshRenderer>().material = hayMat;
    }

    void CreateVillageFence(Vector3 pos, Transform parent, Material fenceMat)
    {
        GameObject fence = new GameObject("VillageFence");
        fence.transform.parent = parent;
        fence.transform.position = pos;

        // 立柱 2 根
        GameObject post1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        post1.transform.parent = fence.transform;
        post1.transform.localPosition = new Vector3(-0.9f, 0f, 0f);
        post1.transform.localScale = new Vector3(0.15f, 1.2f, 0.15f);
        post1.GetComponent<MeshRenderer>().material = fenceMat;

        GameObject post2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        post2.transform.parent = fence.transform;
        post2.transform.localPosition = new Vector3(0.9f, 0f, 0f);
        post2.transform.localScale = new Vector3(0.15f, 1.2f, 0.15f);
        post2.GetComponent<MeshRenderer>().material = fenceMat;

        // 橫板 2 根
        GameObject rail1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rail1.transform.parent = fence.transform;
        rail1.transform.localPosition = new Vector3(0f, 0.3f, 0f);
        rail1.transform.localScale = new Vector3(1.8f, 0.12f, 0.06f);
        rail1.GetComponent<MeshRenderer>().material = fenceMat;

        GameObject rail2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rail2.transform.parent = fence.transform;
        rail2.transform.localPosition = new Vector3(0f, -0.3f, 0f);
        rail2.transform.localScale = new Vector3(1.8f, 0.12f, 0.06f);
        rail2.GetComponent<MeshRenderer>().material = fenceMat;
    }

}

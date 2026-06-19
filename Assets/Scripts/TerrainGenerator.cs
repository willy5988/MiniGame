using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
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

    private int offsetX, offsetZ;

    void Start()
    {
        // 強制設定土地面積與溫室大小，防 Inspector 舊值覆寫
        sizeX = 1600;
        sizeZ = 1600;
        greenhouseSizeX = 160f;
        greenhouseSizeZ = 160f;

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

    float GetHeight(float x, float z)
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
}

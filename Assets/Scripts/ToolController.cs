using UnityEngine;

// 統一的工具控制器，取代舊的 GridBuilder
// 掛在 GameManager 物件上
public class ToolController : MonoBehaviour
{
    public enum Tool { Hoe = 1, Seed = 2, Build = 3 }
    public Tool currentTool = Tool.Hoe;

    [Header("農田")]
    public GameObject farmPlotPrefab;
    public int seedCost = 10;

    [Header("建築")]
    public GameObject[] buildingPrefabs;
    public int[] buildingCosts;
    public int buildIndex = 0;
    public Material previewMaterial;

    private Camera cam;
    private LayerMask groundMask;
    private GameObject previewObj;
    private Material previewMatInst;

    void Start()
    {
        cam = Camera.main;
        groundMask = LayerMask.GetMask("Default");
        if (previewMaterial != null)
            previewMatInst = new Material(previewMaterial);
    }

    void Update()
    {
        // 數字鍵切換工具
        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchTool(Tool.Hoe);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchTool(Tool.Seed);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchTool(Tool.Build);

        // 建築模式 Q/E 切換
        if (currentTool == Tool.Build)
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                buildIndex = (buildIndex - 1 + buildingPrefabs.Length) % buildingPrefabs.Length;
                SpawnPreview();
            }
            if (Input.GetKeyDown(KeyCode.E))
            {
                buildIndex = (buildIndex + 1) % buildingPrefabs.Length;
                SpawnPreview();
            }
        }

        HandleRaycast();
        UpdateHotbarUI();
    }

    void SwitchTool(Tool t)
    {
        currentTool = t;
        DestroyPreview();
        if (t == Tool.Build && buildingPrefabs.Length > 0)
            SpawnPreview();
    }

    void HandleRaycast()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (!Physics.Raycast(ray, out hit, 100f)) return;

        Vector3 snapped = new Vector3(
            Mathf.Round(hit.point.x), 0f, Mathf.Round(hit.point.z));

        if (currentTool == Tool.Hoe)
        {
            DestroyPreview();
            if (Input.GetMouseButtonDown(0))
            {
                // 只能鋤在 Ground 上（非 FarmPlot）
                if (hit.collider.GetComponent<FarmPlot>() == null
                    && hit.collider.name == "Ground")
                {
                    Instantiate(farmPlotPrefab, snapped, Quaternion.identity);
                }
            }
        }
        else if (currentTool == Tool.Seed)
        {
            DestroyPreview();
            if (Input.GetMouseButtonDown(0))
            {
                FarmPlot fp = hit.collider.GetComponent<FarmPlot>();
                if (fp != null && fp.state == FarmPlot.CropState.Empty)
                {
                    if (GameManager.instance.CanAfford(seedCost))
                    {
                        fp.TryPlant(0);
                        GameManager.instance.SpendCoins(seedCost);
                    }
                    else GameManager.instance.ShowWarning("金幣不足！需要 " + seedCost);
                }
                else if (fp != null && fp.state == FarmPlot.CropState.Ready)
                {
                    fp.TryHarvest();
                }
            }
        }
        else if (currentTool == Tool.Build)
        {
            if (previewObj != null)
                previewObj.transform.position = snapped;

            bool blocked = Physics.CheckBox(
                snapped + Vector3.up * 0.5f,
                new Vector3(0.4f, 0.4f, 0.4f),
                Quaternion.identity,
                ~LayerMask.GetMask("Ignore Raycast"));

            int cost = buildIndex < buildingCosts.Length ? buildingCosts[buildIndex] : 0;
            bool canAfford = GameManager.instance.CanAfford(cost);
            bool canBuild = !blocked && canAfford;

            if (previewMatInst != null && previewObj != null)
            {
                previewMatInst.color = canBuild
                    ? new Color(0.2f, 0.8f, 1f, 0.4f)
                    : new Color(1f, 0.2f, 0.2f, 0.4f);
                foreach (var r in previewObj.GetComponentsInChildren<Renderer>())
                    r.material = previewMatInst;
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (!canAfford) GameManager.instance.ShowWarning("金幣不足！需要 " + cost);
                else if (canBuild)
                {
                    Instantiate(buildingPrefabs[buildIndex], snapped, Quaternion.identity);
                    GameManager.instance.SpendCoins(cost);
                }
            }
        }
    }

    void SpawnPreview()
    {
        DestroyPreview();
        if (buildingPrefabs.Length == 0) return;
        previewObj = Instantiate(buildingPrefabs[buildIndex]);
        foreach (var col in previewObj.GetComponentsInChildren<Collider>())
            col.enabled = false;
        if (previewMatInst != null)
            foreach (var r in previewObj.GetComponentsInChildren<Renderer>())
                r.material = previewMatInst;
    }

    void DestroyPreview()
    {
        if (previewObj != null) { Destroy(previewObj); previewObj = null; }
    }

    void UpdateHotbarUI()
    {
        if (GameManager.instance == null || GameManager.instance.cropInfoText == null) return;
        switch (currentTool)
        {
            case Tool.Hoe:
                GameManager.instance.cropInfoText.text = "裝備：🪣 鋤頭  [左鍵鋤地]"; break;
            case Tool.Seed:
                GameManager.instance.cropInfoText.text = "裝備：🌱 種子  (-" + seedCost + " 金幣) [左鍵播種 / 收成]"; break;
            case Tool.Build:
                int c = buildIndex < buildingCosts.Length ? buildingCosts[buildIndex] : 0;
                string bn = buildIndex < buildingPrefabs.Length && buildingPrefabs[buildIndex] != null
                    ? buildingPrefabs[buildIndex].name : "建築";
                GameManager.instance.cropInfoText.text = "裝備：🏠 " + bn + "  (-" + c + " 金幣) [Q/E切換]"; break;
        }
    }

    void OnDestroy()
    {
        DestroyPreview();
        if (previewMatInst != null) Destroy(previewMatInst);
    }
}

using UnityEngine;

public class GridBuilder : MonoBehaviour
{
    public int selectedSlot = 0;
    public int seedCost = 10;
    public LayerMask groundLayer;
    public LayerMask farmPlotLayer;

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) selectedSlot = 0;
        if (Input.GetKeyDown(KeyCode.Alpha2)) selectedSlot = 1;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            // Slot 0: 鋤頭 — 偵測 Ground，生成 FarmPlot
            if (selectedSlot == 0)
            {
                if (Physics.Raycast(ray, out RaycastHit hit, 50f, groundLayer))
                {
                    Vector3 pos = new Vector3(
                        Mathf.Round(hit.point.x),
                        Mathf.Floor(hit.point.y + 0.01f) + 1f,
                        Mathf.Round(hit.point.z)
                    );
                    // 避免重複建立
                    Collider[] cols = Physics.OverlapSphere(pos, 0.3f, farmPlotLayer);
                    if (cols.Length == 0)
                        CreateFarmPlot(pos);
                }
            }

            // Slot 1: 種子 — 偵測 FarmPlot，播種並扣款
            if (selectedSlot == 1)
            {
                if (Physics.Raycast(ray, out RaycastHit hit2, 50f, farmPlotLayer))
                {
                    FarmPlot fp = hit2.collider.GetComponent<FarmPlot>();
                    if (fp != null && fp.state == FarmPlot.CropState.Empty)
                    {
                        if (GameManager.instance.SpendCoins(seedCost))
                            fp.TryPlant(0);
                    }
                    else if (fp != null && fp.state == FarmPlot.CropState.Ready)
                    {
                        fp.TryHarvest();
                    }
                }
            }
        }
    }

    void CreateFarmPlot(Vector3 pos)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "FarmPlot";
        go.transform.position = pos;
        go.transform.localScale = new Vector3(1f, 0.1f, 1f);
        go.layer = Mathf.RoundToInt(Mathf.Log(farmPlotLayer.value, 2));

        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.55f, 0.27f, 0.07f);
        go.GetComponent<MeshRenderer>().material = mat;

        FarmPlot fp = go.AddComponent<FarmPlot>();
        fp.cropTypes = new FarmPlot.CropType[]
        {
            new FarmPlot.CropType
            {
                cropName = "小麥",
                growTime = 10f,
                coinReward = 25,
                readyColor = Color.yellow,
                maxScale = new Vector3(0.4f, 0.8f, 0.4f)
            }
        };
    }
}

using UnityEngine;

public class GridBuilder : MonoBehaviour
{
    [Header("建造設定")]
    public GameObject[] buildingPrefabs;
    public int currentIndex = 0;

    [Header("預覽")]
    public Material previewMaterial;

    private GameObject previewObj;
    private Camera cam;
    private LayerMask groundMask;
    private Material previewMatInstance;

    void Start()
    {
        cam = Camera.main;
        groundMask = LayerMask.GetMask("Default");

        if (previewMaterial != null)
            previewMatInstance = new Material(previewMaterial);

        if (buildingPrefabs.Length > 0)
            SpawnPreview();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            currentIndex = (currentIndex - 1 + buildingPrefabs.Length) % buildingPrefabs.Length;
            SpawnPreview();
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            currentIndex = (currentIndex + 1) % buildingPrefabs.Length;
            SpawnPreview();
        }

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100f, groundMask))
        {
            Vector3 snapped = new Vector3(
                Mathf.Round(hit.point.x),
                0f,
                Mathf.Round(hit.point.z)
            );

            if (previewObj != null)
                previewObj.transform.position = snapped;

            // 防重疊偵測（排除 preview 自身，用縮小的 box）
            bool blocked = Physics.CheckBox(
                snapped + Vector3.up * 0.5f,
                new Vector3(0.4f, 0.4f, 0.4f),
                Quaternion.identity,
                ~LayerMask.GetMask("Ignore Raycast"));

            // 預覽顏色：藍=可放 / 紅=被擋
            if (previewMatInstance != null && previewObj != null)
            {
                previewMatInstance.color = blocked
                    ? new Color(1f, 0.2f, 0.2f, 0.4f)
                    : new Color(0.2f, 0.8f, 1f, 0.4f);
                foreach (var rend in previewObj.GetComponentsInChildren<Renderer>())
                    rend.material = previewMatInstance;
            }

            if (Input.GetMouseButtonDown(0) && !blocked)
            {
                if (buildingPrefabs.Length > 0)
                    Instantiate(buildingPrefabs[currentIndex], snapped, Quaternion.identity);
            }
        }
    }

    void SpawnPreview()
    {
        if (previewObj != null)
            Destroy(previewObj);

        if (buildingPrefabs.Length == 0) return;

        previewObj = Instantiate(buildingPrefabs[currentIndex]);

        foreach (var col in previewObj.GetComponentsInChildren<Collider>())
            col.enabled = false;

        if (previewMatInstance != null)
            foreach (var rend in previewObj.GetComponentsInChildren<Renderer>())
                rend.material = previewMatInstance;
    }

    void OnDestroy()
    {
        if (previewObj != null) Destroy(previewObj);
        if (previewMatInstance != null) Destroy(previewMatInstance);
    }
}

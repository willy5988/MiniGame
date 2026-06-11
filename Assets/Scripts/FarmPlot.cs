using UnityEngine;

public class FarmPlot : MonoBehaviour
{
    public enum CropState { Empty, Growing, Ready }
    public CropState state = CropState.Empty;

    [System.Serializable]
    public class CropType
    {
        public string cropName;
        public float growTime;
        public int coinReward;
        public Color readyColor;
        public Vector3 maxScale;
    }

    public CropType[] cropTypes;
    public int selectedCrop = 0;
    public GameObject cropVisual;

    private float timer = 0f;
    private Renderer plotRenderer;
    private Renderer cropRenderer;

    private static readonly Color ColEmpty   = new Color(0.55f, 0.27f, 0.07f);
    private static readonly Color ColGrowing = new Color(0.95f, 0.85f, 0.1f);

    void Start()
    {
        plotRenderer = GetComponent<Renderer>();
        if (cropVisual != null)
        {
            cropRenderer = cropVisual.GetComponent<Renderer>();
            cropVisual.SetActive(false);
        }
        SetPlotColor(ColEmpty);
    }

    void Update()
    {
        if (state != CropState.Growing) return;
        timer += Time.deltaTime;
        CropType ct = cropTypes[selectedCrop];
        float t = Mathf.Clamp01(timer / ct.growTime);
        if (cropVisual != null)
            cropVisual.transform.localScale = Vector3.Lerp(Vector3.one * 0.1f, ct.maxScale, t);
        SetPlotColor(Color.Lerp(ColGrowing, ct.readyColor, t));
        if (timer >= ct.growTime)
        {
            state = CropState.Ready;
            SetPlotColor(ct.readyColor);
        }
    }

    // 由 ToolController 呼叫播種
    public bool TryPlant(int cropIndex)
    {
        if (state != CropState.Empty) return false;
        selectedCrop = Mathf.Clamp(cropIndex, 0, cropTypes.Length - 1);
        state = CropState.Growing;
        timer = 0f;
        SetPlotColor(ColGrowing);
        if (cropVisual != null)
        {
            cropVisual.SetActive(true);
            cropVisual.transform.localScale = Vector3.one * 0.1f;
            if (cropRenderer != null)
                cropRenderer.material.color = cropTypes[selectedCrop].readyColor;
        }
        return true;
    }

    // 由 ToolController 呼叫收成
    public bool TryHarvest()
    {
        if (state != CropState.Ready) return false;
        GameManager.instance.AddCoins(cropTypes[selectedCrop].coinReward);
        state = CropState.Empty;
        SetPlotColor(ColEmpty);
        if (cropVisual != null) cropVisual.SetActive(false);
        return true;
    }

    void SetPlotColor(Color c)
    {
        if (plotRenderer != null)
            plotRenderer.material.color = c;
    }
}

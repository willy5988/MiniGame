using UnityEngine;
using UnityEngine.UI;

public class WeatherSystem : MonoBehaviour
{
    private static WeatherSystem _instance;
    public static WeatherSystem instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<WeatherSystem>();
                if (_instance == null)
                {
                    GameObject go = GameObject.Find("GameManager");
                    if (go != null) _instance = go.GetComponent<WeatherSystem>();
                }
            }
            return _instance;
        }
    }

    public enum Weather { Sunny, Cloudy, Rainy, Snowy }
    public Weather currentWeather = Weather.Sunny;

    void Awake()
    {
        _instance = this;
    }

    [Header("時間與光照")]
    public float timeOfDay = 8f; // 預設早上 8 點開始
    public float daySpeed = 0.005f; // 預設時間速度為較慢的 0.005f (80分鐘一天)
    
    public int dayCount
    {
        get { return PlayerPrefs.GetInt("WeatherSystem_DayCount", 1); }
        set { PlayerPrefs.SetInt("WeatherSystem_DayCount", value); }
    }

    private int timeSpeedMode = 1; // 0 = 極慢, 1 = 慢 (預設), 2 = 中, 3 = 停
    private Text timeSpeedBtnText;

    private Light sunLight;
    private ParticleSystem rainParticles;
    private ParticleSystem snowParticles;
    private float targetSunIntensity = 1.1f;
    private Color targetSunColor = new Color(1.0f, 0.95f, 0.88f);
    private float currentSunIntensity = 1.0f;
    
    private Text weatherText;

    void Start()
    {
        daySpeed = 0.005f; // 慢 (80分鐘一天)
        timeSpeedMode = 1; // 慢 (預設)

        // 尋找場景中的 Directional Light
        Light[] lights = FindObjectsOfType<Light>();
        foreach (var l in lights)
        {
            if (l.type == LightType.Directional)
            {
                sunLight = l;
                break;
            }
        }

        if (sunLight == null)
        {
            GameObject lightGo = new GameObject("Directional Light");
            sunLight = lightGo.AddComponent<Light>();
            sunLight.type = LightType.Directional;
        }

        // 建立下雨粒子系統
        CreateRainParticleSystem();

        // 建立下雪粒子系統
        CreateSnowParticleSystem();

        // 建立氣候 UI 控制面板
        CreateWeatherUI();

        // 預設為晴天
        SetWeather(Weather.Sunny);
    }

    void CreateRainParticleSystem()
    {
        GameObject rainGo = new GameObject("RainParticleSystem");
        rainParticles = rainGo.AddComponent<ParticleSystem>();
        rainParticles.Stop(); // 立即停止，避免自動播放造成的屬性設定警告
        
        var main = rainParticles.main;
        main.playOnAwake = false;
        main.duration = 10f;
        main.loop = true;
        main.startLifetime = 1.5f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(18f, 22f);
        main.startSize = 0.15f;
        main.gravityModifier = 1.5f;
        main.maxParticles = 2000;
        
        // 設定拉伸公告牌 (Stretched Billboard) 使其像雨滴
        var renderer = rainGo.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Stretch;
        renderer.lengthScale = 3f;
        renderer.cameraVelocityScale = 0f;
        renderer.velocityScale = 0.1f;
        
        // 設定材質 (使用 Sprites/Default)
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        renderer.material.color = new Color(0.6f, 0.8f, 1.0f, 0.4f);

        // 設定發射形狀 (Box)
        var shape = rainParticles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(30f, 30f, 1f);
        shape.rotation = new Vector3(90f, 0f, 0f); // 向下噴灑

        // 設定發射率
        var emission = rainParticles.emission;
        emission.enabled = true;
        emission.rateOverTime = 500f;

        rainParticles.Stop();
    }

    void CreateSnowParticleSystem()
    {
        GameObject snowGo = new GameObject("SnowParticleSystem");
        snowParticles = snowGo.AddComponent<ParticleSystem>();
        snowParticles.Stop(); // 立即停止，避免自動播放
        
        var main = snowParticles.main;
        main.playOnAwake = false;
        main.duration = 10f;
        main.loop = true;
        main.startLifetime = 6.0f; // 雪花飄落較慢，壽命需較長以到達地面
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 3.0f); // 慢速下落
        main.startSize = 0.25f; // 雪花大小
        main.gravityModifier = 0.1f; // 低重力，營造飄落感
        main.maxParticles = 1000;
        
        // 設定廣告牌 (Billboard) 渲染模式
        var renderer = snowGo.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        
        // 設定材質 (使用 Sprites/Default)
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        renderer.material.color = new Color(1.0f, 1.0f, 1.0f, 0.9f); // 白色雪花

        // 設定發射形狀 (Box)
        var shape = snowParticles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(30f, 30f, 1f);
        shape.rotation = new Vector3(90f, 0f, 0f); // 向下發射

        // 設定發射率
        var emission = snowParticles.emission;
        emission.enabled = true;
        emission.rateOverTime = 150f;

        // 啟用噪聲 (Noise) 模組，讓雪花有左右搖擺的飄落效果
        var noise = snowParticles.noise;
        noise.enabled = true;
        noise.strength = 0.3f;
        noise.frequency = 0.5f;
        noise.scrollSpeed = 0.2f;

        snowParticles.Stop();
    }

    void CreateWeatherUI()
    {
        GameObject canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null) return;

        // 建立天氣系統資訊文字
        GameObject textGo = new GameObject("WeatherText");
        textGo.transform.parent = canvasGo.transform;
        
        RectTransform rt = textGo.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 1f); // 右上角
        rt.anchorMax = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-150f, -60f);
        rt.sizeDelta = new Vector2(250f, 60f);

        weatherText = textGo.AddComponent<Text>();
        weatherText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        weatherText.fontSize = 24;
        weatherText.color = Color.white;
        weatherText.alignment = TextAnchor.UpperRight;
        weatherText.text = "天氣: 晴天\n時間: 08:00";

        // 建立氣候與時間切換按鈕面板
        GameObject panelGo = new GameObject("WeatherPanel");
        panelGo.transform.parent = canvasGo.transform;
        
        RectTransform panelRt = panelGo.AddComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0.5f, 1f); // 上方置中
        panelRt.anchorMax = new Vector2(0.5f, 1f);
        panelRt.pivot = new Vector2(0.5f, 1f);
        panelRt.anchoredPosition = new Vector2(0f, -50f);
        panelRt.sizeDelta = new Vector2(660f, 40f); // 調整寬度以容納六個按鈕

        // 背景
        Image panelImg = panelGo.AddComponent<Image>();
        panelImg.color = new Color(0f, 0f, 0f, 0.4f);

        // 建立六個按鈕：晴天、陰天、雨天、下雪、時間流速、切換早晚
        string[] btnLabels = { "晴天", "陰天", "雨天", "下雪", "流速: 慢", "切換早晚" };
        for (int i = 0; i < btnLabels.Length; i++)
        {
            int index = i;
            GameObject btnGo = new GameObject("Btn_" + btnLabels[i]);
            btnGo.transform.parent = panelGo.transform;

            RectTransform btnRt = btnGo.AddComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(0.5f, 0.5f);
            btnRt.anchorMax = new Vector2(0.5f, 0.5f);
            btnRt.pivot = new Vector2(0.5f, 0.5f);
            btnRt.anchoredPosition = new Vector2(-275f + i * 110f, 0f); // 間距 110f
            btnRt.sizeDelta = new Vector2(100f, 30f);

            Image btnImg = btnGo.AddComponent<Image>();
            btnImg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            Button btn = btnGo.AddComponent<Button>();
            
            GameObject btnTextGo = new GameObject("Text");
            btnTextGo.transform.parent = btnGo.transform;
            RectTransform textRt = btnTextGo.AddComponent<RectTransform>();
            textRt.anchoredPosition = Vector3.zero;
            textRt.sizeDelta = new Vector2(100f, 30f);

            Text btnTxt = btnTextGo.AddComponent<Text>();
            btnTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            btnTxt.fontSize = 18;
            btnTxt.color = Color.white;
            btnTxt.alignment = TextAnchor.MiddleCenter;
            btnTxt.text = btnLabels[i];

            if (index == 4)
            {
                timeSpeedBtnText = btnTxt;
                UpdateTimeSpeedButtonText();
            }

            // 綁定事件
            btn.onClick.AddListener(() => OnButtonClick(index));
        }
    }

    void OnButtonClick(int index)
    {
        if (index == 0) SetWeather(Weather.Sunny);
        else if (index == 1) SetWeather(Weather.Cloudy);
        else if (index == 2) SetWeather(Weather.Rainy);
        else if (index == 3) SetWeather(Weather.Snowy);
        else if (index == 4) CycleTimeSpeed();
        else if (index == 5) ToggleTimeOfDay();
    }

    void CycleTimeSpeed()
    {
        timeSpeedMode = (timeSpeedMode + 1) % 4;
        switch (timeSpeedMode)
        {
            case 0:
                daySpeed = 0.0015f; // 極慢
                if (GameManager.instance != null) GameManager.instance.ShowWarning("時間流動：極慢 (266分鐘一天)");
                break;
            case 1:
                daySpeed = 0.005f; // 慢
                if (GameManager.instance != null) GameManager.instance.ShowWarning("時間流動：慢 (80分鐘一天)");
                break;
            case 2:
                daySpeed = 0.015f; // 中
                if (GameManager.instance != null) GameManager.instance.ShowWarning("時間流動：中 (26分鐘一天)");
                break;
            case 3:
                daySpeed = 0f; // 暫停
                if (GameManager.instance != null) GameManager.instance.ShowWarning("時間已暫停");
                break;
        }
        UpdateTimeSpeedButtonText();
    }

    void UpdateTimeSpeedButtonText()
    {
        if (timeSpeedBtnText != null)
        {
            string speedName = "慢";
            if (timeSpeedMode == 0) speedName = "極慢";
            else if (timeSpeedMode == 2) speedName = "中";
            else if (timeSpeedMode == 3) speedName = "停";
            timeSpeedBtnText.text = "流速: " + speedName;
        }
    }

    void ToggleTimeOfDay()
    {
        // 點擊可在白天 (08:00) 與晚上 (20:00) 之間快速切換
        if (timeOfDay > 6f && timeOfDay < 18f)
        {
            timeOfDay = 20f; // 切換為夜晚
        }
        else
        {
            timeOfDay = 8f; // 切換為白天
        }
    }

    public void SetWeather(Weather weather)
    {
        currentWeather = weather;
        switch (weather)
        {
            case Weather.Sunny:
                targetSunIntensity = 1.1f;
                targetSunColor = new Color(1.0f, 0.95f, 0.88f); // 溫暖陽光
                RenderSettings.fog = false;
                if (rainParticles != null) rainParticles.Stop();
                if (snowParticles != null) snowParticles.Stop();
                break;
            case Weather.Cloudy:
                targetSunIntensity = 0.5f;
                targetSunColor = new Color(0.7f, 0.73f, 0.78f); // 灰色陰暗光
                RenderSettings.fog = true;
                RenderSettings.fogColor = new Color(0.6f, 0.62f, 0.65f);
                RenderSettings.fogDensity = 0.015f;
                if (rainParticles != null) rainParticles.Stop();
                if (snowParticles != null) snowParticles.Stop();
                break;
            case Weather.Rainy:
                targetSunIntensity = 0.3f;
                targetSunColor = new Color(0.48f, 0.5f, 0.55f); // 陰雨暗光
                RenderSettings.fog = true;
                RenderSettings.fogColor = new Color(0.4f, 0.42f, 0.45f);
                RenderSettings.fogDensity = 0.025f;
                if (rainParticles != null) rainParticles.Play();
                if (snowParticles != null) snowParticles.Stop();
                break;
            case Weather.Snowy:
                targetSunIntensity = 0.4f;
                targetSunColor = new Color(0.75f, 0.8f, 0.85f); // 雪天偏白冷色光
                RenderSettings.fog = true;
                RenderSettings.fogColor = new Color(0.85f, 0.87f, 0.9f); // 白茫茫的霧氣
                RenderSettings.fogDensity = 0.03f;
                if (rainParticles != null) rainParticles.Stop();
                if (snowParticles != null) snowParticles.Play();
                break;
        }
    }

    void Update()
    {
        // 1. 自動時間輪替 (24小時循環)
        timeOfDay += Time.deltaTime * daySpeed;
        if (timeOfDay >= 24f)
        {
            timeOfDay = 0f;
            dayCount++;
            if (GameManager.instance != null)
            {
                GameManager.instance.ShowWarning("新的一天開始了！目前為第 " + dayCount + " 天");
            }
            if (AchievementManager.instance != null)
            {
                AchievementManager.instance.TrackProgress("days_passed", 1);
            }
        }

        // 2. 太陽旋轉與日夜交替
        if (sunLight != null)
        {
            // X軸旋轉 360 度表示一天。早上6點日出 X=0，正午12點 X=90，下午6點日落 X=180，半夜 X=270
            float angle = (timeOfDay / 24f) * 360f - 90f;
            sunLight.transform.rotation = Quaternion.Euler(angle, -30f, 0f);

            // 判斷白天/黑夜的光照強度調整
            bool isDay = timeOfDay > 5.5f && timeOfDay < 18.5f;
            
            // 白天依天氣調整強度，晚上則調為極弱月光
            float currentTargetIntensity = isDay ? targetSunIntensity : 0.05f;
            Color currentTargetColor = isDay ? targetSunColor : new Color(0.3f, 0.4f, 0.6f); // 冷色月光

            // 平滑過渡光照強度與顏色
            currentSunIntensity = Mathf.Lerp(currentSunIntensity, currentTargetIntensity, Time.deltaTime * 2f);
            sunLight.intensity = currentSunIntensity;
            sunLight.color = Color.Lerp(sunLight.color, currentTargetColor, Time.deltaTime * 2f);

            // 環繞光 (Ambient Light) 配合調整，夜晚調暗
            RenderSettings.ambientLight = Color.Lerp(new Color(0.2f, 0.2f, 0.25f), Color.white * (isDay ? 0.7f : 0.15f), currentSunIntensity);
        }

        // 3. 讓雨滴/雪花粒子系統隨時跟隨玩家頭頂 (以節省渲染效能，若玩家在溫室內則關閉)
        if (rainParticles != null || snowParticles != null)
        {
            GameObject playerGo = GameObject.Find("BlockPlayer");
            if (playerGo != null)
            {
                bool isPlayerInsideGreenhouse = IsPositionInsideGreenhouse(playerGo.transform.position);

                if (isPlayerInsideGreenhouse)
                {
                    // 玩家在溫室內：暫停發射並清除已存在的雨雪粒子
                    if (rainParticles != null && rainParticles.isPlaying)
                    {
                        rainParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    }
                    if (snowParticles != null && snowParticles.isPlaying)
                    {
                        snowParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    }
                }
                else
                {
                    // 玩家在溫室外：正常根據天氣撥放粒子
                    if (currentWeather == Weather.Rainy)
                    {
                        if (rainParticles != null && !rainParticles.isPlaying) rainParticles.Play();
                        if (snowParticles != null && snowParticles.isPlaying) snowParticles.Stop();
                    }
                    else if (currentWeather == Weather.Snowy)
                    {
                        if (snowParticles != null && !snowParticles.isPlaying) snowParticles.Play();
                        if (rainParticles != null && rainParticles.isPlaying) rainParticles.Stop();
                    }
                    else
                    {
                        if (rainParticles != null && rainParticles.isPlaying) rainParticles.Stop();
                        if (snowParticles != null && snowParticles.isPlaying) snowParticles.Stop();
                    }

                    Vector3 targetPos = playerGo.transform.position + Vector3.up * 15f;
                    if (rainParticles != null) rainParticles.transform.position = targetPos;
                    if (snowParticles != null) snowParticles.transform.position = targetPos;
                }
            }
        }

        // 4. 更新 UI 資訊
        if (weatherText != null)
        {
            int hours = Mathf.FloorToInt(timeOfDay);
            int minutes = Mathf.FloorToInt((timeOfDay - hours) * 60f);
            
            string weatherStr = "晴天";
            if (currentWeather == Weather.Cloudy) weatherStr = "陰天";
            else if (currentWeather == Weather.Rainy) weatherStr = "雨天";
            else if (currentWeather == Weather.Snowy) weatherStr = "雪天";

            weatherText.text = string.Format("天氣: {0}\n時間: {1:00}:{2:00} (天數: {3})", weatherStr, hours, minutes, dayCount);
        }
    }

    public bool IsPositionInsideGreenhouse(Vector3 pos)
    {
        if (TerrainGenerator.instance == null) return false;

        Vector3 center = TerrainGenerator.instance.greenhouseCenter;
        float halfX = TerrainGenerator.instance.greenhouseSizeX / 2f;
        float halfZ = TerrainGenerator.instance.greenhouseSizeZ / 2f;

        return (pos.x >= center.x - halfX && pos.x <= center.x + halfX &&
                pos.z >= center.z - halfZ && pos.z <= center.z + halfZ);
    }
}

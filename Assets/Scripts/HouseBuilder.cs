using UnityEngine;

public static class HouseBuilder
{
    public static void BuildCozyHouse(GameObject parent, int typeIndex, Material wallMat, Material roofMat, Material doorMat, Material windowMat)
    {

        // ================= 1. 統一宣告所有材質與色彩，避免作用域與重複創建問題 =================
        Material foundationMat = new Material(Shader.Find("Standard"));
        foundationMat.color = new Color(0.32f, 0.32f, 0.34f); // 深石灰色
        foundationMat.SetFloat("_Glossiness", 0f);

        Material floorMat = new Material(Shader.Find("Standard"));
        floorMat.color = new Color(0.38f, 0.24f, 0.12f); // 溫馨木質地板
        floorMat.SetFloat("_Glossiness", 0f);

        Material porchColumnMat = new Material(Shader.Find("Standard"));
        porchColumnMat.color = new Color(0.42f, 0.28f, 0.15f); // 柱子木色
        porchColumnMat.SetFloat("_Glossiness", 0f);

        Material frameColorMat = new Material(Shader.Find("Standard"));
        frameColorMat.color = new Color(0.25f, 0.18f, 0.12f); // 深色窗框色
        frameColorMat.SetFloat("_Glossiness", 0f);

        Material leavesMat = new Material(Shader.Find("Standard"));
        leavesMat.color = new Color(0.2f, 0.6f, 0.2f);
        leavesMat.SetFloat("_Glossiness", 0f);

        Material woodMat = new Material(Shader.Find("Standard"));
        woodMat.color = new Color(0.55f, 0.38f, 0.2f);
        woodMat.SetFloat("_Glossiness", 0f);

        Material whiteMat = new Material(Shader.Find("Standard"));
        whiteMat.color = Color.white;

        Material metalMat = new Material(Shader.Find("Standard"));
        metalMat.color = new Color(0.2f, 0.2f, 0.22f);
        metalMat.SetFloat("_Glossiness", 0.7f);

        Material handleMat = new Material(Shader.Find("Standard"));
        handleMat.color = new Color(0.9f, 0.75f, 0.15f);
        handleMat.SetFloat("_Glossiness", 0.8f);

        Material brickMat = new Material(Shader.Find("Standard"));
        brickMat.color = new Color(0.58f, 0.22f, 0.18f); // 紅磚
        brickMat.SetFloat("_Glossiness", 0f);

        Material smokeMat = new Material(Shader.Find("Standard"));
        smokeMat.color = new Color(0.85f, 0.85f, 0.85f, 0.35f);
        smokeMat.SetFloat("_Mode", 3f);
        smokeMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        smokeMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        smokeMat.SetInt("_ZWrite", 0);
        smokeMat.EnableKeyword("_ALPHABLEND_ON");
        smokeMat.renderQueue = 3000;

        Material candleMat = new Material(Shader.Find("Standard"));
        candleMat.color = Color.white;

        Material flameMat = new Material(Shader.Find("Standard"));
        flameMat.color = new Color(1.0f, 0.6f, 0f);
        flameMat.EnableKeyword("_EMISSION");
        flameMat.SetColor("_EmissionColor", new Color(0.8f, 0.4f, 0f));

        Material blanketRed = new Material(Shader.Find("Standard")); 
        blanketRed.color = new Color(0.76f, 0.18f, 0.18f);

        Material blanketWhite = new Material(Shader.Find("Standard")); 
        blanketWhite.color = new Color(0.95f, 0.95f, 0.92f);

        Material fireMat = new Material(Shader.Find("Standard"));
        fireMat.color = new Color(1.0f, 0.4f, 0f);
        fireMat.EnableKeyword("_EMISSION");
        fireMat.SetColor("_EmissionColor", new Color(1.5f, 0.5f, 0f));

        Material redB = new Material(Shader.Find("Standard")); redB.color = Color.red;
        Material blueB = new Material(Shader.Find("Standard")); blueB.color = Color.blue;
        Material greenB = new Material(Shader.Find("Standard")); greenB.color = Color.green;
        Material yellowB = new Material(Shader.Find("Standard")); yellowB.color = Color.yellow;
        Material purpB = new Material(Shader.Find("Standard")); purpB.color = new Color(0.6f, 0.1f, 0.7f);

        Material plateMat = new Material(Shader.Find("Standard")); 
        plateMat.color = new Color(0.9f, 0.9f, 0.9f);

        Material tomatoMat = new Material(Shader.Find("Standard")); 
        tomatoMat.color = Color.red;

        Material breadMat = new Material(Shader.Find("Standard")); 
        breadMat.color = new Color(0.68f, 0.45f, 0.18f);

        Material rugMat = new Material(Shader.Find("Standard"));
        rugMat.color = new Color(0.2f, 0.45f, 0.28f); // 墨綠色

        Material brightYellow = new Material(Shader.Find("Standard"));
        brightYellow.color = new Color(0.95f, 0.82f, 0.1f);

        Material bulbGlow = new Material(Shader.Find("Standard"));
        bulbGlow.color = new Color(1.0f, 0.9f, 0.6f);
        bulbGlow.EnableKeyword("_EMISSION");
        bulbGlow.SetColor("_EmissionColor", new Color(0.8f, 0.7f, 0.4f));

        Material bedBaseMat = new Material(Shader.Find("Standard")); 
        bedBaseMat.color = new Color(0.2f, 0.2f, 0.22f);

        Material sheetMat = new Material(Shader.Find("Standard")); 
        sheetMat.color = new Color(0.15f, 0.4f, 0.65f);

        Material sideCabinetMat = new Material(Shader.Find("Standard")); 
        sideCabinetMat.color = new Color(0.75f, 0.65f, 0.55f);

        Material sofaMat = new Material(Shader.Find("Standard"));
        sofaMat.color = new Color(0.8f, 0.8f, 0.83f);
        sofaMat.SetFloat("_Glossiness", 0f);

        Material pillowOrange = new Material(Shader.Find("Standard")); 
        pillowOrange.color = new Color(0.92f, 0.46f, 0.08f);

        Material pillowTeal = new Material(Shader.Find("Standard")); 
        pillowTeal.color = new Color(0.08f, 0.5f, 0.58f);

        Material glassFruitPlate = new Material(Shader.Find("Standard"));
        glassFruitPlate.color = new Color(0.9f, 0.9f, 0.9f, 0.6f);

        Material tvCaseMat = new Material(Shader.Find("Standard")); 
        tvCaseMat.color = new Color(0.08f, 0.08f, 0.08f);

        Material tvScreenGlow = new Material(Shader.Find("Standard"));
        tvScreenGlow.color = new Color(0f, 0.72f, 0.9f);
        tvScreenGlow.EnableKeyword("_EMISSION");
        tvScreenGlow.SetColor("_EmissionColor", new Color(0f, 0.36f, 0.45f));

        Material gameGreen = new Material(Shader.Find("Standard")); 
        gameGreen.color = Color.green;

        Material luxuryRugMat = new Material(Shader.Find("Standard"));
        luxuryRugMat.color = new Color(0.85f, 0.85f, 0.85f); // 奶白色

        Material darkStoneMat = new Material(Shader.Find("Standard"));
        darkStoneMat.color = new Color(0.24f, 0.24f, 0.26f);

        Material blackMetalMat = new Material(Shader.Find("Standard"));
        blackMetalMat.color = Color.black;

        Material blueprintMat = new Material(Shader.Find("Standard")); 
        blueprintMat.color = new Color(0.1f, 0.3f, 0.8f);

        Material steelMat = new Material(Shader.Find("Standard")); 
        steelMat.color = Color.grey;
        steelMat.SetFloat("_Glossiness", 0.6f);

        Material waterMat = new Material(Shader.Find("Standard")); 
        waterMat.color = new Color(0.1f, 0.5f, 0.9f);

        Material crateMat = new Material(Shader.Find("Standard")); 
        crateMat.color = new Color(0.48f, 0.3f, 0.14f);

        Material hayMat = new Material(Shader.Find("Standard")); 
        hayMat.color = new Color(0.85f, 0.72f, 0.2f);
        hayMat.SetFloat("_Glossiness", 0f);

        Material frameMat = new Material(Shader.Find("Standard"));
        frameMat.color = new Color(0.3f, 0.2f, 0.1f); // 木紋框

        Material paintingMat = new Material(Shader.Find("Standard"));
        paintingMat.color = new Color(0.2f, 0.6f, 0.35f);
        paintingMat.EnableKeyword("_EMISSION");
        paintingMat.SetColor("_EmissionColor", new Color(0.02f, 0.1f, 0.04f));


        // ================= 2. 建立地基與支撐柱 =================
        // 地基 (8.2 x 0.2 x 8.2)，略大於房屋主體
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 0.1f, 0f), new Vector3(8.2f, 0.2f, 8.2f), parent.transform, foundationMat);

        // 四個角落的粗石柱 (高 3.6，厚 0.3)
        CreateChildPart(PrimitiveType.Cube, new Vector3(-3.95f, 1.9f, -3.95f), new Vector3(0.3f, 3.6f, 0.3f), parent.transform, foundationMat);
        CreateChildPart(PrimitiveType.Cube, new Vector3(3.95f, 1.9f, -3.95f), new Vector3(0.3f, 3.6f, 0.3f), parent.transform, foundationMat);
        CreateChildPart(PrimitiveType.Cube, new Vector3(-3.95f, 1.9f, 3.95f), new Vector3(0.3f, 3.6f, 0.3f), parent.transform, foundationMat);
        CreateChildPart(PrimitiveType.Cube, new Vector3(3.95f, 1.9f, 3.95f), new Vector3(0.3f, 3.6f, 0.3f), parent.transform, foundationMat);

        // 3. 建立室內木地板 (7.8 x 0.02 x 7.8)
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 0.21f, 0f), new Vector3(7.8f, 0.02f, 7.8f), parent.transform, floorMat);

        // 4. 建立中空牆壁 (高度 3.6，牆體厚度 0.2)
        // 左牆
        CreateChildPart(PrimitiveType.Cube, new Vector3(-3.9f, 1.9f, 0f), new Vector3(0.2f, 3.6f, 7.8f), parent.transform, wallMat);
        // 右牆
        CreateChildPart(PrimitiveType.Cube, new Vector3(3.9f, 1.9f, 0f), new Vector3(0.2f, 3.6f, 7.8f), parent.transform, wallMat);
        // 後牆
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 1.9f, -3.9f), new Vector3(7.8f, 3.6f, 0.2f), parent.transform, wallMat);

        // 前牆 (門寬 1.6f，高 2.2f，置中)
        // 前左牆 (寬度 3.0f, 置中位置在 -2.3f)
        CreateChildPart(PrimitiveType.Cube, new Vector3(-2.3f, 1.9f, 3.9f), new Vector3(3.0f, 3.6f, 0.2f), parent.transform, wallMat);
        // 前右牆 (寬度 3.0f, 置中位置在 2.3f)
        CreateChildPart(PrimitiveType.Cube, new Vector3(2.3f, 1.9f, 3.9f), new Vector3(3.0f, 3.6f, 0.2f), parent.transform, wallMat);
        // 門頂牆 (高度 1.4f, 置中於 2.9f, 寬度 1.6f)
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 3.0f, 3.9f), new Vector3(1.6f, 1.4f, 0.2f), parent.transform, wallMat);

        // 5. 自動大門 (寬 1.6f, 高 2.2f)
        GameObject doorPivot = new GameObject("Door_Pivot");
        doorPivot.transform.parent = parent.transform;
        doorPivot.transform.localPosition = new Vector3(-0.8f, 0.2f, 3.9f);
        doorPivot.transform.localRotation = Quaternion.identity;

        GameObject doorPanel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        doorPanel.name = "Door_Panel";
        doorPanel.transform.parent = doorPivot.transform;
        doorPanel.transform.localPosition = new Vector3(0.8f, 1.1f, 0f);
        doorPanel.transform.localRotation = Quaternion.identity; // 確保與旋轉門軸對齊，避免門板縮放錯位
        doorPanel.transform.localScale = new Vector3(1.6f, 2.2f, 0.1f);
        doorPanel.GetComponent<MeshRenderer>().material = doorMat;

        // 經典黃銅門把
        GameObject handle = CreateDetailPart(PrimitiveType.Sphere, new Vector3(0.6f, 0f, 0.1f), new Vector3(0.14f, 0.14f, 0.14f), doorPanel.transform, handleMat);

        // 門軸自動門元件
        AutomaticDoor autoDoor = doorPivot.AddComponent<AutomaticDoor>();
        autoDoor.Setup(0f, -90f); // 預設關閉為 0 度，開門向內轉 90 度

        // 6. 門前精緻階梯 (兩階石磚)
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 0.1f, 4.3f), new Vector3(2.2f, 0.1f, 0.6f), parent.transform, foundationMat);
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 0.05f, 4.7f), new Vector3(2.2f, 0.1f, 0.4f), parent.transform, foundationMat);

        // 7. 門前木質雨遮遮陽棚 (Porch / Overhang Roof)
        CreateDetailPart(PrimitiveType.Cube, new Vector3(-1.3f, 1.9f, 4.5f), new Vector3(0.12f, 3.6f, 0.12f), parent.transform, porchColumnMat);
        CreateDetailPart(PrimitiveType.Cube, new Vector3(1.3f, 1.9f, 4.5f), new Vector3(0.12f, 3.6f, 0.12f), parent.transform, porchColumnMat);
        // 雨遮頂部
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 3.65f, 4.25f), new Vector3(3.0f, 0.12f, 0.9f), parent.transform, roofMat);

        // 8. 精緻外凸格子窗與窗邊綠意花盆 (左、右、後牆)
        // 左牆窗戶
        BuildWindowWithFrame(new Vector3(-3.9f, 2.0f, 0f), new Vector3(2.2f, 1.3f, 0.02f), Quaternion.Euler(0f, 90f, 0f), parent.transform, windowMat, frameColorMat);
        BuildFlowerPot(new Vector3(-4.05f, 1.25f, 0f), Quaternion.Euler(0f, 90f, 0f), parent.transform, porchColumnMat, foundationMat, leavesMat);

        // 右牆窗戶
        BuildWindowWithFrame(new Vector3(3.9f, 2.0f, 0f), new Vector3(2.2f, 1.3f, 0.02f), Quaternion.Euler(0f, 90f, 0f), parent.transform, windowMat, frameColorMat);
        BuildFlowerPot(new Vector3(4.05f, 1.25f, 0f), Quaternion.Euler(0f, 90f, 0f), parent.transform, porchColumnMat, foundationMat, leavesMat);

        // 後牆窗戶
        BuildWindowWithFrame(new Vector3(0f, 2.0f, -3.9f), new Vector3(2.2f, 1.3f, 0.02f), Quaternion.identity, parent.transform, windowMat, frameColorMat);
        BuildFlowerPot(new Vector3(0f, 1.25f, -4.05f), Quaternion.identity, parent.transform, porchColumnMat, foundationMat, leavesMat);


        // ================= 9. 各房屋主題內裝 =================
        if (typeIndex == 0) // 【鄉村小屋 Cabin - 紅頂人字頂，溫暖柴火】
        {
            // 9-1. 屋頂構造 (人字雙斜屋頂 + 三角形山牆)
            CreateChildPart(PrimitiveType.Cube, new Vector3(-2.2f, 4.8f, 0f), Quaternion.Euler(0f, 0f, 28f), new Vector3(4.9f, 0.2f, 8.4f), parent.transform, roofMat);
            CreateChildPart(PrimitiveType.Cube, new Vector3(2.2f, 4.8f, 0f), Quaternion.Euler(0f, 0f, -28f), new Vector3(4.9f, 0.2f, 8.4f), parent.transform, roofMat);

            // 前後三角形山牆 (Gables - 遮擋屋頂空隙)
            for (int i = 0; i < 5; i++)
            {
                float hOffset = i * 0.3f;
                float width = 7.2f - (i * 1.5f);
                CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 3.85f + hOffset, 3.9f), new Vector3(width, 0.3f, 0.15f), parent.transform, wallMat);
                CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 3.85f + hOffset, -3.9f), new Vector3(width, 0.3f, 0.15f), parent.transform, wallMat);
            }

            // 紅磚煙囪 + 飄動煙霧
            CreateChildPart(PrimitiveType.Cube, new Vector3(2.2f, 5.0f, -2.2f), new Vector3(0.8f, 2.4f, 0.8f), parent.transform, brickMat);

            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.2f, 6.4f, -2.2f), new Vector3(0.4f, 0.4f, 0.4f), parent.transform, smokeMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.4f, 7.0f, -2.4f), new Vector3(0.32f, 0.32f, 0.32f), parent.transform, smokeMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.1f, 7.6f, -2.0f), new Vector3(0.25f, 0.25f, 0.25f), parent.transform, smokeMat);

            // 9-2. 蠟燭吊燈 (Chandelier)
            GameObject chandelier = new GameObject("Chandelier");
            chandelier.transform.parent = parent.transform;
            chandelier.transform.localPosition = new Vector3(0f, 3.1f, 0f);

            CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, 0.25f, 0f), new Vector3(0.06f, 0.5f, 0.06f), chandelier.transform, metalMat);
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(0f, 0f, 0f), new Vector3(0.8f, 0.04f, 0.8f), chandelier.transform, metalMat);

            Vector3[] candlePositions = {
                new Vector3(0.35f, 0.12f, 0f),
                new Vector3(-0.35f, 0.12f, 0f),
                new Vector3(0f, 0.12f, 0.35f),
                new Vector3(0f, 0.12f, -0.35f)
            };
            foreach (var cp in candlePositions)
            {
                CreateDetailPart(PrimitiveType.Cylinder, cp, new Vector3(0.06f, 0.12f, 0.06f), chandelier.transform, candleMat);
                CreateDetailPart(PrimitiveType.Sphere, cp + new Vector3(0f, 0.08f, 0f), new Vector3(0.05f, 0.07f, 0.05f), chandelier.transform, flameMat);
            }

            // 9-3. 鄉村經典雙人紅白格子床
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-2.6f, 0.4f, -2.4f), new Vector3(2.2f, 0.4f, 2.6f), parent.transform, woodMat); // 床架
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-2.6f, 0.9f, -3.6f), new Vector3(2.2f, 1.0f, 0.2f), parent.transform, woodMat); // 床頭板

            CreateDetailPart(PrimitiveType.Cube, new Vector3(-3.1f, 0.68f, -3.1f), new Vector3(0.7f, 0.16f, 0.45f), parent.transform, whiteMat); // 枕頭1
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-2.1f, 0.68f, -3.1f), new Vector3(0.7f, 0.16f, 0.45f), parent.transform, whiteMat); // 枕頭2

            // 紅白格子相間棉被床面 (Voxel 格子)
            for (int ix = 0; ix < 4; ix++)
            {
                for (int iz = 0; iz < 4; iz++)
                {
                    float bx = -3.35f + ix * 0.5f;
                    float bz = -2.625f + iz * 0.45f;
                    Material blockMat = ((ix + iz) % 2 == 0) ? blanketRed : blanketWhite;
                    CreateDetailPart(PrimitiveType.Cube, new Vector3(bx, 0.62f, bz), new Vector3(0.5f, 0.12f, 0.45f), parent.transform, blockMat);
                }
            }

            // 9-4. 壁爐架構
            CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 0.7f, -3.5f), new Vector3(2.0f, 1.0f, 0.6f), parent.transform, brickMat); // 底座
            CreateChildPart(PrimitiveType.Cube, new Vector3(-0.8f, 1.7f, -3.5f), new Vector3(0.4f, 1.0f, 0.6f), parent.transform, brickMat); // 左柱
            CreateChildPart(PrimitiveType.Cube, new Vector3(0.8f, 1.7f, -3.5f), new Vector3(0.4f, 1.0f, 0.6f), parent.transform, brickMat); // 右柱
            CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 2.3f, -3.5f), new Vector3(2.0f, 0.2f, 0.6f), parent.transform, brickMat); // 拱頂
            CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 2.45f, -3.4f), new Vector3(2.2f, 0.1f, 0.8f), parent.transform, woodMat);  // 置物木台面

            // 壁爐柴火與火苗
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(-0.2f, 0.3f, -3.4f), Quaternion.Euler(0f, 30f, 90f), new Vector3(0.12f, 0.45f, 0.12f), parent.transform, woodMat);
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(0.2f, 0.3f, -3.4f), Quaternion.Euler(0f, -30f, 90f), new Vector3(0.12f, 0.45f, 0.12f), parent.transform, woodMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, 0.38f, -3.4f), new Vector3(0.4f, 0.3f, 0.35f), parent.transform, fireMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-0.1f, 0.45f, -3.45f), new Vector3(0.22f, 0.22f, 0.22f), parent.transform, fireMat);

            // 內置溫暖橘光
            GameObject fireplaceLight = new GameObject("FireplaceLight");
            fireplaceLight.transform.parent = parent.transform;
            fireplaceLight.transform.localPosition = new Vector3(0f, 0.5f, -3.1f);
            Light fLightComp = fireplaceLight.AddComponent<Light>();
            fLightComp.type = LightType.Point;
            fLightComp.range = 7f;
            fLightComp.intensity = 1.8f;
            fLightComp.color = new Color(1.0f, 0.5f, 0.15f);

            // 置物木台面上的裝飾品：小木鐘與燭台
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, 2.6f, -3.4f), new Vector3(0.25f, 0.2f, 0.15f), parent.transform, woodMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, 2.6f, -3.32f), new Vector3(0.15f, 0.12f, 0.01f), parent.transform, whiteMat); // 鐘面
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(0.6f, 2.6f, -3.4f), new Vector3(0.06f, 0.15f, 0.06f), parent.transform, candleMat);
            CreateDetailPart(PrimitiveType.Sphere, new Vector3(0.6f, 2.72f, -3.4f), new Vector3(0.04f, 0.05f, 0.04f), parent.transform, flameMat);

            // 9-5. 大型木質書櫃與七彩藏書
            CreateChildPart(PrimitiveType.Cube, new Vector3(3.5f, 1.7f, -1.2f), new Vector3(0.6f, 3.0f, 2.0f), parent.transform, woodMat);
            // 書架隔板
            for (float ry = 0.8f; ry <= 2.8f; ry += 0.6f)
            {
                CreateChildPart(PrimitiveType.Cube, new Vector3(3.45f, ry, -1.2f), new Vector3(0.05f, 0.05f, 1.96f), parent.transform, foundationMat);
            }

            // 下層
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.38f, 0.5f, -1.8f), new Vector3(0.12f, 0.45f, 0.15f), parent.transform, redB);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.38f, 0.5f, -1.65f), new Vector3(0.12f, 0.42f, 0.14f), parent.transform, blueB);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.38f, 0.5f, -1.5f), new Vector3(0.12f, 0.48f, 0.12f), parent.transform, greenB);
            // 中層
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.38f, 1.1f, -1.2f), new Vector3(0.12f, 0.45f, 0.15f), parent.transform, yellowB);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.38f, 1.1f, -1.05f), new Vector3(0.12f, 0.45f, 0.13f), parent.transform, purpB);
            // 上層
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.38f, 1.7f, -0.6f), new Vector3(0.12f, 0.45f, 0.15f), parent.transform, redB);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.38f, 1.7f, -0.75f), new Vector3(0.12f, 0.45f, 0.15f), parent.transform, greenB);

            // 9-6. 溫馨餐桌組 (鋪上餐巾，擺放餐盤、麵包與水杯)
            CreateChildPart(PrimitiveType.Cube, new Vector3(2.4f, 0.72f, 1.8f), new Vector3(1.6f, 0.06f, 1.6f), parent.transform, woodMat); // 餐桌桌面
            // 四個桌腳
            CreateDetailPart(PrimitiveType.Cube, new Vector3(1.7f, 0.38f, 1.1f), new Vector3(0.1f, 0.7f, 0.1f), parent.transform, woodMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.1f, 0.38f, 1.1f), new Vector3(0.1f, 0.7f, 0.1f), parent.transform, woodMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(1.7f, 0.38f, 2.5f), new Vector3(0.1f, 0.7f, 0.1f), parent.transform, woodMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.1f, 0.38f, 2.5f), new Vector3(0.1f, 0.7f, 0.1f), parent.transform, woodMat);

            // 餐椅兩張
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.4f, 0.42f, 0.7f), new Vector3(0.6f, 0.08f, 0.6f), parent.transform, woodMat); // 椅子1座墊
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.4f, 0.21f, 0.7f), new Vector3(0.5f, 0.42f, 0.5f), parent.transform, woodMat); // 椅子1底座
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.4f, 0.75f, 0.44f), new Vector3(0.6f, 0.6f, 0.08f), parent.transform, woodMat);  // 椅子1靠背

            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.4f, 0.42f, 2.9f), new Vector3(0.6f, 0.08f, 0.6f), parent.transform, woodMat); // 椅子2座墊
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.4f, 0.21f, 2.9f), new Vector3(0.5f, 0.42f, 0.5f), parent.transform, woodMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.4f, 0.75f, 3.16f), new Vector3(0.6f, 0.6f, 0.08f), parent.transform, woodMat);

            // 桌上餐盤與食物
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.4f, 0.76f, 1.8f), new Vector3(0.6f, 0.01f, 1.4f), parent.transform, whiteMat); // 桌巾
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(2.4f, 0.77f, 1.4f), new Vector3(0.35f, 0.01f, 0.35f), parent.transform, plateMat); // 餐盤1
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(2.4f, 0.77f, 2.2f), new Vector3(0.35f, 0.01f, 0.35f), parent.transform, plateMat); // 餐盤2

            // 沙拉與番茄 (餐盤1)
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.4f, 0.8f, 1.4f), new Vector3(0.12f, 0.08f, 0.12f), parent.transform, leavesMat);
            CreateDetailPart(PrimitiveType.Sphere, new Vector3(2.43f, 0.82f, 1.43f), new Vector3(0.08f, 0.08f, 0.08f), parent.transform, tomatoMat);
            // 麵包塊 (餐盤2)
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.4f, 0.8f, 2.2f), new Vector3(0.18f, 0.1f, 0.14f), parent.transform, breadMat);

            // 9-7. 鄉村綠色大地毯
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, 0.22f, -0.2f), new Vector3(3.2f, 0.01f, 3.2f), parent.transform, rugMat);
        }
        else if (typeIndex == 1) // 【現代別墅 Villa - 平頂防護欄，頂樓露台，豪華液晶電視沙發組】
        {
            // 9-1. 屋頂構造 (平頂 + 玻璃護欄 + 露台沙發與遮陽傘)
            CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 3.75f, 0f), new Vector3(8.2f, 0.15f, 8.2f), parent.transform, roofMat); // 露台地板

            // 圍欄立柱 ( corners )
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-4.0f, 4.25f, -4.0f), new Vector3(0.12f, 0.85f, 0.12f), parent.transform, metalMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(4.0f, 4.25f, -4.0f), new Vector3(0.12f, 0.85f, 0.12f), parent.transform, metalMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-4.0f, 4.25f, 4.0f), new Vector3(0.12f, 0.85f, 0.12f), parent.transform, metalMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(4.0f, 4.25f, 4.0f), new Vector3(0.12f, 0.85f, 0.12f), parent.transform, metalMat);

            // 玻璃護欄面板 (半透明藍)
            CreateChildPart(PrimitiveType.Cube, new Vector3(-4.0f, 4.2f, 0f), new Vector3(0.06f, 0.8f, 7.8f), parent.transform, windowMat);
            CreateChildPart(PrimitiveType.Cube, new Vector3(4.0f, 4.2f, 0f), new Vector3(0.06f, 0.8f, 7.8f), parent.transform, windowMat);
            CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 4.2f, -4.0f), new Vector3(7.8f, 0.8f, 0.06f), parent.transform, windowMat);
            // 前側護欄留出中間，左右分開
            CreateChildPart(PrimitiveType.Cube, new Vector3(-2.4f, 4.2f, 4.0f), new Vector3(3.0f, 0.8f, 0.06f), parent.transform, windowMat);
            CreateChildPart(PrimitiveType.Cube, new Vector3(2.4f, 4.2f, 4.0f), new Vector3(3.0f, 0.8f, 0.06f), parent.transform, windowMat);

            // 露台奢華休閒躺椅與巨型遮陽傘
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-2.0f, 3.95f, -1.8f), new Vector3(1.6f, 0.25f, 0.7f), parent.transform, whiteMat); // 躺椅
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-2.4f, 4.15f, -1.8f), new Vector3(0.6f, 0.18f, 0.65f), parent.transform, woodMat);  // 躺椅靠枕
            
            // 遮陽傘立柱
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(-2.0f, 4.8f, -0.6f), new Vector3(0.08f, 1.8f, 0.08f), parent.transform, metalMat);
            // 遮陽傘布 (多個圓柱重疊模擬立體感)
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(-2.0f, 5.75f, -0.6f), new Vector3(1.8f, 0.05f, 1.8f), parent.transform, brightYellow);
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(-2.0f, 5.8f, -0.6f), new Vector3(1.3f, 0.08f, 1.3f), parent.transform, brightYellow);
            CreateDetailPart(PrimitiveType.Sphere, new Vector3(-2.0f, 5.86f, -0.6f), new Vector3(0.2f, 0.15f, 0.2f), parent.transform, metalMat);

            // 9-2. 現代極簡軌道燈 (Chandelier)
            GameObject tracks = new GameObject("ModernLightTrack");
            tracks.transform.parent = parent.transform;
            tracks.transform.localPosition = new Vector3(0f, 3.55f, 0f);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, -0.1f, 0f), new Vector3(2.5f, 0.05f, 0.08f), tracks.transform, metalMat);

            CreateDetailPart(PrimitiveType.Cube, new Vector3(-0.8f, -0.25f, 0f), new Vector3(0.12f, 0.24f, 0.12f), tracks.transform, bulbGlow);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, -0.25f, 0f), new Vector3(0.12f, 0.24f, 0.12f), tracks.transform, bulbGlow);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0.8f, -0.25f, 0f), new Vector3(0.12f, 0.24f, 0.12f), tracks.transform, bulbGlow);

            // 9-3. 現代輕奢深灰大床與床頭櫃組
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-2.6f, 0.38f, -2.4f), new Vector3(2.2f, 0.3f, 2.6f), parent.transform, bedBaseMat); // 床架
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-2.6f, 0.9f, -3.6f), new Vector3(2.4f, 1.1f, 0.15f), parent.transform, bedBaseMat); // 床頭軟包板

            CreateDetailPart(PrimitiveType.Cube, new Vector3(-2.6f, 0.58f, -2.3f), new Vector3(2.1f, 0.15f, 2.2f), parent.transform, sheetMat); // 床單
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-2.6f, 0.6f, -1.35f), new Vector3(2.1f, 0.13f, 0.35f), parent.transform, whiteMat); // 折起白色被角
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-3.1f, 0.68f, -3.1f), new Vector3(0.75f, 0.15f, 0.45f), parent.transform, whiteMat); // 枕頭1
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-2.1f, 0.68f, -3.1f), new Vector3(0.75f, 0.15f, 0.45f), parent.transform, whiteMat); // 枕頭2

            // 兩側床頭櫃
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-3.55f, 0.42f, -3.4f), new Vector3(0.45f, 0.45f, 0.45f), parent.transform, sideCabinetMat); // 左邊
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-1.65f, 0.42f, -3.4f), new Vector3(0.45f, 0.45f, 0.45f), parent.transform, sideCabinetMat); // 右邊
            // 床頭櫃上的迷你觸控桌燈
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(-1.65f, 0.72f, -3.4f), new Vector3(0.14f, 0.15f, 0.14f), parent.transform, whiteMat);
            CreateDetailPart(PrimitiveType.Sphere, new Vector3(-1.65f, 0.82f, -3.4f), new Vector3(0.1f, 0.1f, 0.1f), parent.transform, bulbGlow);

            // 9-4. 現代客廳豪華沙發茶几組 (含彩色抱枕)
            // L型沙發主體 (Z方向延伸)
            CreateChildPart(PrimitiveType.Cube, new Vector3(2.3f, 0.42f, -1.8f), new Vector3(0.8f, 0.4f, 2.4f), parent.transform, sofaMat); // 座墊架
            CreateChildPart(PrimitiveType.Cube, new Vector3(2.6f, 0.85f, -1.8f), new Vector3(0.2f, 0.7f, 2.4f), parent.transform, sofaMat); // 靠背
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.3f, 0.6f, -3.1f), new Vector3(0.8f, 0.4f, 0.2f), parent.transform, sofaMat);  // 扶手

            // L型沙發側翼轉角 (X方向延伸)
            CreateChildPart(PrimitiveType.Cube, new Vector3(1.5f, 0.42f, -0.9f), new Vector3(0.8f, 0.4f, 0.8f), parent.transform, sofaMat);
            CreateChildPart(PrimitiveType.Cube, new Vector3(1.5f, 0.85f, -0.6f), new Vector3(0.8f, 0.7f, 0.2f), parent.transform, sofaMat);

            // 拋置跳色抱枕 (旋轉調整)
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.42f, 0.68f, -1.4f), Quaternion.Euler(15f, 15f, 0f), new Vector3(0.15f, 0.35f, 0.35f), parent.transform, pillowOrange);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.42f, 0.68f, -2.2f), Quaternion.Euler(15f, -15f, 0f), new Vector3(0.15f, 0.35f, 0.35f), parent.transform, pillowTeal);

            // 現代鋼化玻璃茶几
            CreateDetailPart(PrimitiveType.Cube, new Vector3(1.1f, 0.42f, -2.1f), new Vector3(1.0f, 0.05f, 1.4f), parent.transform, windowMat); // 玻璃面
            // 茶几金屬腳架
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0.65f, 0.25f, -1.45f), new Vector3(0.06f, 0.3f, 0.06f), parent.transform, metalMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(1.55f, 0.25f, -1.45f), new Vector3(0.06f, 0.3f, 0.06f), parent.transform, metalMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0.65f, 0.25f, -2.75f), new Vector3(0.06f, 0.3f, 0.06f), parent.transform, metalMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(1.55f, 0.25f, -2.75f), new Vector3(0.06f, 0.3f, 0.06f), parent.transform, metalMat);

            // 茶几上的精緻果盤與幾何茶杯
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(1.1f, 0.46f, -2.1f), new Vector3(0.3f, 0.02f, 0.3f), parent.transform, glassFruitPlate);
            CreateDetailPart(PrimitiveType.Sphere, new Vector3(1.1f, 0.5f, -2.1f), new Vector3(0.08f, 0.08f, 0.08f), parent.transform, tomatoMat); // 紅蘋果
            CreateDetailPart(PrimitiveType.Sphere, new Vector3(1.14f, 0.49f, -2.06f), new Vector3(0.07f, 0.07f, 0.07f), parent.transform, brightYellow); // 黃香蕉/橙

            // 9-5. 液晶電視與電視胡桃木矮櫃
            // 胡桃木矮櫃
            CreateChildPart(PrimitiveType.Cube, new Vector3(-2.4f, 0.42f, 1.8f), new Vector3(0.5f, 0.45f, 2.5f), parent.transform, woodMat);
            // 電視機主體架在左側牆面
            CreateChildPart(PrimitiveType.Cube, new Vector3(-3.85f, 1.8f, 1.8f), new Vector3(0.08f, 1.3f, 2.1f), parent.transform, tvCaseMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-3.76f, 1.8f, 1.8f), new Vector3(0.01f, 1.2f, 2.0f), parent.transform, tvScreenGlow);

            // 像素畫：經典天空、綠地、金幣箱 (模擬運作畫面)
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-3.75f, 1.4f, 1.8f), new Vector3(0.01f, 0.4f, 2.0f), parent.transform, gameGreen); // 綠地
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-3.74f, 1.9f, 1.5f), new Vector3(0.01f, 0.18f, 0.18f), parent.transform, brightYellow); // 金幣寶箱
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-3.74f, 1.9f, 2.1f), new Vector3(0.01f, 0.18f, 0.18f), parent.transform, brightYellow);

            // 9-6. 室內綠意植栽 (圓形花盆 + 高度不一的綠葉)
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(3.3f, 0.5f, 3.3f), new Vector3(0.48f, 0.6f, 0.48f), parent.transform, whiteMat); // 大白盆
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.3f, 0.9f, 3.3f), new Vector3(0.18f, 0.6f, 0.18f), parent.transform, leavesMat); // 葉子1
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.2f, 1.1f, 3.4f), new Vector3(0.15f, 0.9f, 0.15f), parent.transform, leavesMat); // 葉子2
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.4f, 1.3f, 3.2f), new Vector3(0.12f, 1.2f, 0.12f), parent.transform, leavesMat); // 葉子3

            // 9-7. 現代輕奢客廳大毛毯
            CreateDetailPart(PrimitiveType.Cube, new Vector3(1.2f, 0.22f, -1.8f), new Vector3(2.4f, 0.01f, 2.2f), parent.transform, luxuryRugMat);
        }
        else // typeIndex == 2 【穀倉工坊 Barn - 拱形頂，吊燈，重型工作台，熔煉爐，麥草垛】
        {
            // 10-1. 屋頂構造 (經典複式拱形雙斜穀倉頂 + 三角形山牆)
            CreateChildPart(PrimitiveType.Cube, new Vector3(-2.8f, 4.4f, 0f), Quaternion.Euler(0f, 0f, 45f), new Vector3(2.4f, 0.2f, 8.4f), parent.transform, roofMat);
            CreateChildPart(PrimitiveType.Cube, new Vector3(2.8f, 4.4f, 0f), Quaternion.Euler(0f, 0f, -45f), new Vector3(2.4f, 0.2f, 8.4f), parent.transform, roofMat);
            CreateChildPart(PrimitiveType.Cube, new Vector3(-1.0f, 5.25f, 0f), Quaternion.Euler(0f, 0f, 18f), new Vector3(2.2f, 0.2f, 8.4f), parent.transform, roofMat);
            CreateChildPart(PrimitiveType.Cube, new Vector3(1.0f, 5.25f, 0f), Quaternion.Euler(0f, 0f, -18f), new Vector3(2.2f, 0.2f, 8.4f), parent.transform, roofMat);

            // 前後複式拱頂山牆封口
            for (int i = 0; i < 6; i++)
            {
                float hOffset = i * 0.3f;
                float width = 7.0f - (i * 1.1f);
                CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 3.85f + hOffset, 3.9f), new Vector3(width, 0.3f, 0.15f), parent.transform, wallMat);
                CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 3.85f + hOffset, -3.9f), new Vector3(width, 0.3f, 0.15f), parent.transform, wallMat);
            }

            // 石質重型排煙囪
            CreateChildPart(PrimitiveType.Cube, new Vector3(-2.2f, 5.0f, -2.2f), new Vector3(0.8f, 2.4f, 0.8f), parent.transform, darkStoneMat);

            // 10-2. 工業吊鏈鐵籠燈
            GameObject ironLamp = new GameObject("IndustrialLamp");
            ironLamp.transform.parent = parent.transform;
            ironLamp.transform.localPosition = new Vector3(0f, 3.0f, 0f);

            CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, 0.3f, 0f), new Vector3(0.04f, 0.6f, 0.04f), ironLamp.transform, blackMetalMat); // 吊鏈
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, 0.05f, 0f), new Vector3(0.24f, 0.05f, 0.24f), ironLamp.transform, blackMetalMat); // 底架
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, -0.05f, 0f), new Vector3(0.16f, 0.16f, 0.16f), ironLamp.transform, flameMat);   // 燈芯

            // 10-3. 重型實木工作台 (置有萬力、藍圖與鍛造手錘)
            CreateChildPart(PrimitiveType.Cube, new Vector3(2.6f, 0.72f, 0.5f), new Vector3(1.2f, 0.08f, 3.0f), parent.transform, woodMat); // 檯面
            // 鐵桌角 (4 粗柱)
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.1f, 0.38f, -0.8f), new Vector3(0.12f, 0.7f, 0.12f), parent.transform, blackMetalMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.1f, 0.38f, -0.8f), new Vector3(0.12f, 0.7f, 0.12f), parent.transform, blackMetalMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.1f, 0.38f, 1.8f), new Vector3(0.12f, 0.7f, 0.12f), parent.transform, blackMetalMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(3.1f, 0.38f, 1.8f), new Vector3(0.12f, 0.7f, 0.12f), parent.transform, blackMetalMat);
            // 檯面下雙抽屜
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.6f, 0.5f, 0.5f), new Vector3(1.0f, 0.3f, 1.2f), parent.transform, woodMat);

            // 藍色藍圖圖紙
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.5f, 0.77f, 0.5f), new Vector3(0.5f, 0.01f, 0.8f), parent.transform, blueprintMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.5f, 0.78f, 0.5f), new Vector3(0.4f, 0.01f, 0.04f), parent.transform, whiteMat); // 白線條

            // 鋼製虎鉗 (Vice)
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.6f, 0.82f, -0.6f), new Vector3(0.35f, 0.18f, 0.25f), parent.transform, steelMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(2.6f, 0.86f, -0.6f), new Vector3(0.06f, 0.06f, 0.45f), parent.transform, metalMat); // 手柄

            // 10-4. 石磚鍛造爐 & 大鐵砧
            // 鍛造爐 Y = 0.2 to 1.6
            CreateChildPart(PrimitiveType.Cube, new Vector3(-2.6f, 0.8f, 1.8f), new Vector3(1.6f, 1.2f, 1.6f), parent.transform, brickMat);
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-2.6f, 0.8f, 1.8f), new Vector3(1.0f, 0.6f, 1.0f), parent.transform, metalMat); // 爐口內凹槽
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-2.6f, 0.82f, 1.8f), new Vector3(0.6f, 0.1f, 0.6f), parent.transform, fireMat); // 發光燃煤

            // 鐵砧 (Anvil)
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-1.2f, 0.42f, 1.8f), new Vector3(0.6f, 0.45f, 0.6f), parent.transform, woodMat); // 墊木基座
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-1.2f, 0.74f, 1.8f), new Vector3(0.35f, 0.2f, 0.75f), parent.transform, steelMat); // 砧體
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-1.2f, 0.79f, 2.22f), new Vector3(0.18f, 0.1f, 0.3f), parent.transform, steelMat); // 砧角

            // 冷卻水桶
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(-0.5f, 0.38f, 1.8f), new Vector3(0.4f, 0.3f, 0.4f), parent.transform, steelMat); // 桶身
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(-0.5f, 0.47f, 1.8f), new Vector3(0.36f, 0.1f, 0.36f), parent.transform, waterMat); // 水面

            // 10-5. 儲物木箱與金屬綁帶鐵箍木桶
            CreateChildPart(PrimitiveType.Cube, new Vector3(-2.6f, 0.52f, -2.6f), new Vector3(0.85f, 0.65f, 0.85f), parent.transform, crateMat); // 箱1
            CreateChildPart(PrimitiveType.Cube, new Vector3(-2.6f, 1.05f, -2.6f), new Vector3(0.65f, 0.5f, 0.65f), parent.transform, crateMat);  // 箱2 (疊加)

            // 帶鐵環的木桶
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(-1.4f, 0.62f, -2.6f), new Vector3(0.7f, 0.8f, 0.7f), parent.transform, woodMat); // 木桶
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(-1.4f, 0.38f, -2.6f), new Vector3(0.72f, 0.05f, 0.72f), parent.transform, steelMat); // 下鐵箍
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(-1.4f, 0.82f, -2.6f), new Vector3(0.72f, 0.05f, 0.72f), parent.transform, steelMat); // 上鐵箍

            // 10-6. 疊放的麥草捆 (Hay Bales)
            GameObject hay1 = CreateDetailPart(PrimitiveType.Cylinder, new Vector3(1.3f, 0.62f, -2.4f), new Vector3(1.2f, 0.8f, 1.2f), parent.transform, hayMat); // 站立1
            hay1.transform.localRotation = Quaternion.identity;
            GameObject hay2 = CreateDetailPart(PrimitiveType.Cylinder, new Vector3(2.4f, 0.62f, -2.4f), new Vector3(1.0f, 0.8f, 1.0f), parent.transform, hayMat); // 站立2
            hay2.transform.localRotation = Quaternion.identity;
            GameObject hay3 = CreateDetailPart(PrimitiveType.Cylinder, new Vector3(1.8f, 1.4f, -2.4f), new Vector3(0.9f, 0.8f, 0.9f), parent.transform, hayMat); // 橫躺
            hay3.transform.localRotation = Quaternion.Euler(0f, 45f, 90f);

            // 捆繩 (黑繩環繞)
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(1.3f, 0.42f, -2.4f), new Vector3(1.22f, 0.04f, 1.22f), parent.transform, blackMetalMat);
            CreateDetailPart(PrimitiveType.Cylinder, new Vector3(1.3f, 0.82f, -2.4f), new Vector3(1.22f, 0.04f, 1.22f), parent.transform, blackMetalMat);

            // 10-7. 後牆大型壁掛式木質工具架與工具 (十字鎬、大鐵鎚)
            CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 1.8f, -3.8f), new Vector3(2.5f, 1.2f, 0.04f), parent.transform, woodMat); // 背景板
            
            // 十字鎬 Pickaxe
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-0.4f, 1.8f, -3.76f), new Vector3(0.04f, 0.9f, 0.04f), parent.transform, woodMat); // 柄
            CreateDetailPart(PrimitiveType.Cube, new Vector3(-0.4f, 2.2f, -3.76f), new Vector3(0.5f, 0.06f, 0.04f), parent.transform, steelMat);  // 鎬頭

            // 大鐵鎚 Sledgehammer
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0.4f, 1.8f, -3.76f), new Vector3(0.04f, 0.9f, 0.04f), parent.transform, woodMat); // 柄
            CreateDetailPart(PrimitiveType.Cube, new Vector3(0.4f, 2.2f, -3.76f), new Vector3(0.24f, 0.12f, 0.16f), parent.transform, steelMat); // 鐵頭
        }

        // ================= 壁掛精賽世界地圖相框 =================
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 2.0f, -3.88f), new Vector3(1.6f, 0.9f, 0.02f), parent.transform, frameMat); // 外框
        CreateChildPart(PrimitiveType.Cube, new Vector3(0f, 2.0f, -3.86f), new Vector3(1.4f, 0.7f, 0.02f), parent.transform, paintingMat); // 畫作

        // ================= 溫馨天花板點光源 =================
        GameObject centerLight = new GameObject("CeilingWarmLight");
        centerLight.transform.parent = parent.transform;
        centerLight.transform.localPosition = new Vector3(0f, 3.0f, 0f);
        Light plComp = centerLight.AddComponent<Light>();
        plComp.type = LightType.Point;
        plComp.range = 10.0f;
        plComp.intensity = 1.8f;
        plComp.color = new Color(1.0f, 0.85f, 0.65f); // 暖黃色燈光
        plComp.shadows = LightShadows.None;
    }

    public static void CreateChildPart(PrimitiveType type, Vector3 localPos, Vector3 scale, Transform parent, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = "Part_" + type.ToString();
        part.transform.parent = parent;
        part.transform.localPosition = localPos;
        part.transform.localRotation = Quaternion.identity; // 確保與父物件方向完全一致，避免旋轉變形
        part.transform.localScale = scale;
        part.GetComponent<MeshRenderer>().material = mat;
    }

    public static void CreateChildPart(PrimitiveType type, Vector3 localPos, Quaternion localRot, Vector3 scale, Transform parent, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = "Part_" + type.ToString();
        part.transform.parent = parent;
        part.transform.localPosition = localPos;
        part.transform.localRotation = localRot;
        part.transform.localScale = scale;
        part.GetComponent<MeshRenderer>().material = mat;
    }

    public static GameObject CreateDetailPart(PrimitiveType type, Vector3 localPos, Vector3 scale, Transform parent, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = "Detail_" + type.ToString();
        Object.Destroy(part.GetComponent<Collider>()); // 去除多餘碰撞，防止卡位與提高運行效率
        part.transform.parent = parent;
        part.transform.localPosition = localPos;
        part.transform.localRotation = Quaternion.identity; // 確保與父物件方向完全一致，避免旋轉變形
        part.transform.localScale = scale;
        part.GetComponent<MeshRenderer>().material = mat;
        return part;
    }

    public static GameObject CreateDetailPart(PrimitiveType type, Vector3 localPos, Quaternion localRot, Vector3 scale, Transform parent, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = "Detail_" + type.ToString();
        Object.Destroy(part.GetComponent<Collider>());
        part.transform.parent = parent;
        part.transform.localPosition = localPos;
        part.transform.localRotation = localRot;
        part.transform.localScale = scale;
        part.GetComponent<MeshRenderer>().material = mat;
        return part;
    }

    private static void BuildWindowWithFrame(Vector3 pos, Vector3 scale, Quaternion rotation, Transform parent, Material glassMat, Material frameMat)
    {
        // 1. 玻璃面板
        GameObject glass = GameObject.CreatePrimitive(PrimitiveType.Cube);
        glass.name = "Window_Glass";
        glass.transform.parent = parent;
        glass.transform.localPosition = pos;
        glass.transform.localRotation = rotation;
        glass.transform.localScale = scale;
        glass.GetComponent<MeshRenderer>().material = glassMat;

        // 2. 外部立體格子木框
        GameObject frameContainer = new GameObject("Window_Frame");
        frameContainer.transform.parent = parent;
        frameContainer.transform.localPosition = pos;
        frameContainer.transform.localRotation = rotation;

        float w = scale.x;
        float h = scale.y;
        float t = scale.z;
        float frameThick = 0.08f;
        float frameDep = t + 0.05f;

        // 四邊外框
        CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, h / 2f, 0f), new Vector3(w + frameThick, frameThick, frameDep), frameContainer.transform, frameMat);
        CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, -h / 2f, 0f), new Vector3(w + frameThick, frameThick, frameDep), frameContainer.transform, frameMat);
        CreateDetailPart(PrimitiveType.Cube, new Vector3(-w / 2f, 0f, 0f), new Vector3(frameThick, h, frameDep), frameContainer.transform, frameMat);
        CreateDetailPart(PrimitiveType.Cube, new Vector3(w / 2f, 0f, 0f), new Vector3(frameThick, h, frameDep), frameContainer.transform, frameMat);

        // 十字格線分隔條
        CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(w, frameThick * 0.7f, frameDep - 0.01f), frameContainer.transform, frameMat);
        CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(frameThick * 0.7f, h, frameDep - 0.01f), frameContainer.transform, frameMat);
    }

    private static void BuildFlowerPot(Vector3 pos, Quaternion rotation, Transform parent, Material woodMat, Material soilMat, Material leavesMat)
    {
        GameObject potContainer = new GameObject("Window_FlowerPot");
        potContainer.transform.parent = parent;
        potContainer.transform.localPosition = pos;
        potContainer.transform.localRotation = rotation;

        // 木花槽
        CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(1.6f, 0.22f, 0.35f), potContainer.transform, woodMat);
        // 泥土
        CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, 0.06f, 0f), new Vector3(1.5f, 0.14f, 0.28f), potContainer.transform, soilMat);

        // 紅白藍三朵小花
        Material redF = new Material(Shader.Find("Standard")); redF.color = new Color(0.9f, 0.15f, 0.15f);
        Material whiteF = new Material(Shader.Find("Standard")); whiteF.color = Color.white;
        Material blueF = new Material(Shader.Find("Standard")); blueF.color = new Color(0.18f, 0.45f, 0.95f);

        // 左邊
        CreateDetailPart(PrimitiveType.Cube, new Vector3(-0.45f, 0.15f, 0f), new Vector3(0.18f, 0.18f, 0.18f), potContainer.transform, leavesMat);
        CreateDetailPart(PrimitiveType.Sphere, new Vector3(-0.45f, 0.26f, 0f), new Vector3(0.14f, 0.14f, 0.14f), potContainer.transform, redF);

        // 中間
        CreateDetailPart(PrimitiveType.Cube, new Vector3(0f, 0.2f, 0f), new Vector3(0.2f, 0.22f, 0.2f), potContainer.transform, leavesMat);
        CreateDetailPart(PrimitiveType.Sphere, new Vector3(0f, 0.32f, 0f), new Vector3(0.15f, 0.15f, 0.15f), potContainer.transform, whiteF);

        // 右邊
        CreateDetailPart(PrimitiveType.Cube, new Vector3(0.45f, 0.15f, 0f), new Vector3(0.18f, 0.18f, 0.18f), potContainer.transform, leavesMat);
        CreateDetailPart(PrimitiveType.Sphere, new Vector3(0.45f, 0.26f, 0f), new Vector3(0.14f, 0.14f, 0.14f), potContainer.transform, blueF);
    }
}

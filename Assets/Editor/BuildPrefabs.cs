using UnityEngine;
using UnityEditor;

public class BuildPrefabs : MonoBehaviour
{
    [MenuItem("Tools/Rebuild Building Prefabs")]
    public static void Rebuild()
    {
        var white = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/WhiteMat.mat");
        var red   = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/RedMat.mat");
        var brown = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/BrownMat.mat");

        // ── Building_A ──
        var rootA = new GameObject("Building_A");
        var bcA = rootA.AddComponent<BoxCollider>();
        bcA.center = new Vector3(0, 0.75f, 0);
        bcA.size   = new Vector3(1f, 1.5f, 1f);

        Part("Wall", rootA, new Vector3(0, 0.5f, 0),     new Vector3(1f, 1f, 1f),          white);
        Part("Door", rootA, new Vector3(0, 0.2f, 0.51f), new Vector3(0.3f, 0.4f, 0.05f),   brown);
        var roofA = Part("Roof", rootA, new Vector3(0, 1.2f, 0), new Vector3(0.85f, 0.85f, 0.85f), red);
        roofA.transform.localEulerAngles = new Vector3(45, 45, 0);

        PrefabUtility.SaveAsPrefabAssetAndConnect(rootA, "Assets/Prefabs/Building_A.prefab", InteractionMode.AutomatedAction);
        DestroyImmediate(rootA);

        // ── Building_B ──
        var rootB = new GameObject("Building_B");
        var bcB = rootB.AddComponent<BoxCollider>();
        bcB.center = new Vector3(0, 1f, 0);
        bcB.size   = new Vector3(1.2f, 2f, 1.2f);

        Part("Floor1",  rootB, new Vector3(0, 0.5f,   0),     new Vector3(1.2f, 1f,   1.2f),  red);
        Part("Floor2",  rootB, new Vector3(0, 1.5f,   0),     new Vector3(0.9f, 1f,   0.9f),  red);
        Part("Window",  rootB, new Vector3(0, 1.5f,   0.46f), new Vector3(0.3f, 0.3f, 0.05f), white);
        var roofB = Part("Roof", rootB, new Vector3(0, 2.25f, 0), new Vector3(0.75f, 0.75f, 0.75f), brown);
        roofB.transform.localEulerAngles = new Vector3(45, 45, 0);

        PrefabUtility.SaveAsPrefabAssetAndConnect(rootB, "Assets/Prefabs/Building_B.prefab", InteractionMode.AutomatedAction);
        DestroyImmediate(rootB);

        Debug.Log("Prefabs rebuilt!");
    }

    static GameObject Part(string name, GameObject parent, Vector3 pos, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = pos;
        go.transform.localScale    = scale;
        DestroyImmediate(go.GetComponent<BoxCollider>());
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }
}

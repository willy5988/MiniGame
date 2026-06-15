using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    void Start()
    {
        GameObject root = new GameObject("TerrainRoot");
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = Color.green;

        for (int x = -15; x <= 15; x++)
        {
            for (int z = -15; z <= 15; z++)
            {
                float n = Mathf.PerlinNoise((x + 1000) * 0.1f, (z + 1000) * 0.1f);
                int h = Mathf.FloorToInt(n * 5f);

                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.position = new Vector3(x, h, z);
                cube.transform.parent = root.transform;
                cube.GetComponent<MeshRenderer>().material = mat;
                if (cube.GetComponent<BoxCollider>() == null)
                    cube.AddComponent<BoxCollider>();
            }
        }
    }
}

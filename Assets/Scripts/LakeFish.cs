using UnityEngine;
using System.Collections;

public class LakeFish : MonoBehaviour
{
    public string fishType = "吳郭魚";
    public Color mainColor = Color.grey;
    public Color spotColor = Color.white;
    public float sizeScale = 1.0f;
    public float swimSpeed = 1.5f;
    public float turnSpeed = 1.2f;

    private Vector3 targetPosition;
    private Transform tailPivot;
    private float wiggleSpeed = 15f;
    private float wiggleRange = 25f; // degrees

    private Vector3 lakeCenter = new Vector3(80f, 0f, 80f);
    private float swimRadius = 31f; // keep inside lake (radius 35)
    private float minDepth = -3.2f;
    private float maxDepth = -0.9f;

    void Start()
    {
        // Apply random offset to parameters to prevent synchronized movements
        wiggleSpeed += Random.Range(-2f, 2f);
        swimSpeed += Random.Range(-0.4f, 0.4f);
        turnSpeed += Random.Range(-0.3f, 0.3f);

        // Apply scale
        transform.localScale = Vector3.one * sizeScale;

        CreateFishVisuals();
        ChooseNewTarget();
    }

    void Update()
    {
        SwimTowardsTarget();
        AnimateFish();
    }

    void CreateFishVisuals()
    {
        // Body
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(body.GetComponent<Collider>());
        body.name = "Body";
        body.transform.parent = transform;
        body.transform.localPosition = Vector3.zero;
        body.transform.localRotation = Quaternion.identity;
        body.transform.localScale = new Vector3(0.2f, 0.3f, 0.7f);

        Material bodyMat = new Material(Shader.Find("Standard"));
        bodyMat.color = mainColor;
        bodyMat.SetFloat("_Glossiness", 0.4f);
        body.GetComponent<MeshRenderer>().sharedMaterial = bodyMat;

        // Spots if Koi
        if (fishType == "大錦鯉")
        {
            GameObject spot = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(spot.GetComponent<Collider>());
            spot.name = "Spot";
            spot.transform.parent = body.transform;
            spot.transform.localPosition = new Vector3(0f, 0.51f, 0.1f);
            spot.transform.localRotation = Quaternion.identity;
            spot.transform.localScale = new Vector3(0.7f, 0.1f, 0.4f);

            Material spotMat = new Material(Shader.Find("Standard"));
            spotMat.color = spotColor;
            spot.GetComponent<MeshRenderer>().sharedMaterial = spotMat;
        }

        // Tail Pivot
        GameObject tPivotGo = new GameObject("TailPivot");
        tPivotGo.transform.parent = transform;
        tPivotGo.transform.localPosition = new Vector3(0f, 0f, -0.3f);
        tPivotGo.transform.localRotation = Quaternion.identity;
        tailPivot = tPivotGo.transform;

        // Tail Fin Mesh
        GameObject tailMesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(tailMesh.GetComponent<Collider>());
        tailMesh.name = "TailFin";
        tailMesh.transform.parent = tailPivot;
        tailMesh.transform.localPosition = new Vector3(0f, 0f, -0.12f);
        tailMesh.transform.localRotation = Quaternion.identity;
        tailMesh.transform.localScale = new Vector3(0.04f, 0.28f, 0.22f);

        Material tailMat = new Material(Shader.Find("Standard"));
        tailMat.color = mainColor;
        tailMesh.GetComponent<MeshRenderer>().sharedMaterial = tailMat;

        // Fins (Left & Right)
        CreateFin(new Vector3(-0.11f, -0.05f, 0.12f), Quaternion.Euler(0f, -30f, -10f), true);
        CreateFin(new Vector3(0.11f, -0.05f, 0.12f), Quaternion.Euler(0f, 30f, 10f), false);

        // Dorsal Fin
        GameObject dorsal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(dorsal.GetComponent<Collider>());
        dorsal.name = "DorsalFin";
        dorsal.transform.parent = transform;
        dorsal.transform.localPosition = new Vector3(0f, 0.2f, 0.05f);
        dorsal.transform.localRotation = Quaternion.Euler(15f, 0f, 0f);
        dorsal.transform.localScale = new Vector3(0.04f, 0.15f, 0.28f);
        dorsal.GetComponent<MeshRenderer>().sharedMaterial = tailMat;

        // Eyes (Left & Right)
        CreateEye(new Vector3(-0.09f, 0.08f, 0.22f));
        CreateEye(new Vector3(0.09f, 0.08f, 0.22f));
    }

    void CreateFin(Vector3 localPos, Quaternion localRot, bool isLeft)
    {
        GameObject fin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(fin.GetComponent<Collider>());
        fin.name = isLeft ? "LeftFin" : "RightFin";
        fin.transform.parent = transform;
        fin.transform.localPosition = localPos;
        fin.transform.localRotation = localRot;
        fin.transform.localScale = new Vector3(0.02f, 0.08f, 0.2f);

        Material finMat = new Material(Shader.Find("Standard"));
        finMat.color = mainColor;
        fin.GetComponent<MeshRenderer>().sharedMaterial = finMat;
    }

    void CreateEye(Vector3 localPos)
    {
        GameObject eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(eye.GetComponent<Collider>());
        eye.name = "Eye";
        eye.transform.parent = transform;
        eye.transform.localPosition = localPos;
        eye.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);

        Material eyeMat = new Material(Shader.Find("Standard"));
        eyeMat.color = Color.black;
        eye.GetComponent<MeshRenderer>().sharedMaterial = eyeMat;
    }

    void ChooseNewTarget()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float dist = Random.Range(0f, swimRadius);
        float x = lakeCenter.x + Mathf.Cos(angle) * dist;
        float z = lakeCenter.z + Mathf.Sin(angle) * dist;
        float y = Random.Range(minDepth, maxDepth);

        targetPosition = new Vector3(x, y, z);
    }

    void SwimTowardsTarget()
    {
        Vector3 dir = (targetPosition - transform.position);
        if (dir.magnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }

        transform.Translate(Vector3.forward * swimSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 2f)
        {
            ChooseNewTarget();
        }
    }

    void AnimateFish()
    {
        if (tailPivot != null)
        {
            float angle = Mathf.Sin(Time.time * wiggleSpeed) * wiggleRange;
            tailPivot.localRotation = Quaternion.Euler(0f, angle, 0f);
        }
    }
}
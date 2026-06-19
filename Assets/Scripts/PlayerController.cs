using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float runSpeedMultiplier = 1.8f;
    public float rotateSpeed = 200f;
    public float jumpForce = 6f;
    public Transform legL, legR;

    private Rigidbody rb;
    private bool jumpQueued = false;
    private int currentStyleIndex = 0;
    private float yaw = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // 套用預設造型 (農夫)
        ApplyStyle(0);

        yaw = transform.eulerAngles.y;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
            jumpQueued = true;

        // 滑鼠水平旋轉 (Yaw)
        if (GameManager.isWalkingMode)
        {
            float mouseX = Input.GetAxis("Mouse X") * rotateSpeed * 0.008f;
            yaw += mouseX;
            rb.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
        else
        {
            // 在種田模式下，隨時同步 yaw 為當前的 transform.eulerAngles.y
            yaw = transform.eulerAngles.y;
        }

        // 按 C 鍵更換人物造型
        if (Input.GetKeyDown(KeyCode.C))
        {
            currentStyleIndex = (currentStyleIndex + 1) % 4;
            ApplyStyle(currentStyleIndex);
            if (GameManager.instance != null)
            {
                GameManager.instance.ShowWarning("造型已切換: " + GetStyleName(currentStyleIndex) + " (按 C 鍵切換)");
            }
        }

        // 腿部動畫
        if (legL != null && legR != null)
        {
            float xzSpeed = new Vector3(rb.velocity.x, 0, rb.velocity.z).magnitude;
            if (xzSpeed > 0.1f)
            {
                bool isMoving = GameManager.isWalkingMode 
                    ? (Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f || Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f)
                    : Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f;
                bool isRunning = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && isMoving;
                float swingSpeed = isRunning ? 18f : 10f;
                float swingAngle = isRunning ? 40f : 30f;
                float angle = Mathf.Sin(Time.time * swingSpeed) * swingAngle;
                legL.localRotation = Quaternion.Euler(angle, 0, 0);
                legR.localRotation = Quaternion.Euler(-angle, 0, 0);
            }
            else
            {
                legL.localRotation = Quaternion.identity;
                legR.localRotation = Quaternion.identity;
            }
        }
    }

    void FixedUpdate()
    {
        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");

        // 判斷是否在跑步 (按住 Shift 鍵且有在移動)
        bool isMoving = GameManager.isWalkingMode 
            ? (Mathf.Abs(v) > 0.1f || Mathf.Abs(h) > 0.1f)
            : Mathf.Abs(v) > 0.1f;
        
        bool isRunning = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && isMoving;
        float currentSpeed = isRunning ? moveSpeed * runSpeedMultiplier : moveSpeed;

        if (GameManager.isWalkingMode)
        {
            // 走路模式：A/D 鍵左右橫移 (Strafe)，不進行鍵盤旋轉 (由滑鼠控制旋轉)
            Vector3 move = (transform.forward * v + transform.right * h);
            if (move.magnitude > 1f) move.Normalize(); // 避免斜向移動變快
            move *= currentSpeed;
            rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
        }
        else
        {
            // 種田模式：A/D 鍵旋轉人物 (左右轉)，W/S 鍵前後移動
            Quaternion deltaRot = Quaternion.Euler(0, h * rotateSpeed * Time.fixedDeltaTime, 0);
            rb.MoveRotation(rb.rotation * deltaRot);

            Vector3 move = transform.forward * v * currentSpeed;
            rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);
        }

        // 跳躍
        if (jumpQueued)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpQueued = false;
        }
    }

    bool IsGrounded()
    {
        // 修正：從 Y=0.5f 往下打，以防與地表初始重疊導致 SphereCast 被 Unity 忽略
        return Physics.SphereCast(
            transform.position + Vector3.up * 0.5f,
            0.2f,
            Vector3.down,
            out _,
            0.45f
        );
    }

    string GetStyleName(int index)
    {
        switch (index)
        {
            case 0: return "原野農夫";
            case 1: return "皇家騎士";
            case 2: return "可愛熊貓";
            case 3: return "神秘巫師";
            default: return "預設";
        }
    }

    void ApplyStyle(int index)
    {
        Transform body = transform.Find("Body");
        Transform head = transform.Find("Head");
        Transform armL = transform.Find("ArmL");
        Transform armR = transform.Find("ArmR");
        Transform legL = transform.Find("LegL");
        Transform legR = transform.Find("LegR");

        // 清除舊有的配件物件
        var accessories = new System.Collections.Generic.List<GameObject>();
        if (head != null)
        {
            foreach (Transform child in head)
            {
                if (child.name.StartsWith("Accessory_"))
                    accessories.Add(child.gameObject);
            }
        }
        if (body != null)
        {
            foreach (Transform child in body)
            {
                if (child.name.StartsWith("Accessory_"))
                    accessories.Add(child.gameObject);
            }
        }
        foreach (var acc in accessories)
        {
            Destroy(acc);
        }

        // 輔助函式：安全設定顏色
        System.Action<Transform, Color> setCol = (t, c) =>
        {
            if (t == null) return;
            var r = t.GetComponent<Renderer>();
            if (r != null)
            {
                r.material.color = c;
                r.material.SetFloat("_Glossiness", 0f);
            }
        };

        Color skinColor = new Color(1.0f, 0.82f, 0.7f);

        if (index == 0) // 原野農夫
        {
            setCol(head, skinColor);
            setCol(body, new Color(0.15f, 0.45f, 0.8f)); // 藍色上衣/吊帶褲
            setCol(armL, skinColor);
            setCol(armR, skinColor);
            setCol(legL, new Color(0.35f, 0.22f, 0.1f)); // 棕色靴子
            setCol(legR, new Color(0.35f, 0.22f, 0.1f));

            // 草帽
            if (head != null)
            {
                GameObject strawHat = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(strawHat.GetComponent<Collider>());
                strawHat.name = "Accessory_StrawHat";
                strawHat.transform.parent = head;
                strawHat.transform.localPosition = new Vector3(0f, 0.52f, 0f);
                strawHat.transform.localRotation = Quaternion.identity;
                strawHat.transform.localScale = new Vector3(1.3f, 0.05f, 1.3f);
                
                Material strawMat = new Material(Shader.Find("Standard"));
                strawMat.color = new Color(0.9f, 0.8f, 0.35f); // 麥黃色
                strawHat.GetComponent<MeshRenderer>().sharedMaterial = strawMat;
            }
        }
        else if (index == 1) // 皇家騎士
        {
            Color steelColor = new Color(0.6f, 0.62f, 0.65f);
            setCol(head, steelColor); // 頭盔
            setCol(body, steelColor); // 盔甲
            setCol(armL, steelColor);
            setCol(armR, steelColor);
            setCol(legL, new Color(0.35f, 0.35f, 0.38f)); // 暗鋼色
            setCol(legR, new Color(0.35f, 0.35f, 0.38f));

            // 紅羽毛
            if (head != null)
            {
                GameObject feather = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(feather.GetComponent<Collider>());
                feather.name = "Accessory_Feather";
                feather.transform.parent = head;
                feather.transform.localPosition = new Vector3(0f, 0.65f, -0.2f);
                feather.transform.localRotation = Quaternion.Euler(20f, 0f, 0f);
                feather.transform.localScale = new Vector3(0.08f, 0.35f, 0.15f);
                
                Material featherMat = new Material(Shader.Find("Standard"));
                featherMat.color = Color.red;
                feather.GetComponent<MeshRenderer>().sharedMaterial = featherMat;
            }
        }
        else if (index == 2) // 可愛熊貓
        {
            setCol(head, Color.white);
            setCol(body, Color.white);
            setCol(armL, Color.black);
            setCol(armR, Color.black);
            setCol(legL, Color.black);
            setCol(legR, Color.black);

            // 熊貓耳朵
            if (head != null)
            {
                GameObject earL = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(earL.GetComponent<Collider>());
                earL.name = "Accessory_EarL";
                earL.transform.parent = head;
                earL.transform.localPosition = new Vector3(-0.35f, 0.45f, 0f);
                earL.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                
                Material earMat = new Material(Shader.Find("Standard"));
                earMat.color = Color.black;
                earL.GetComponent<MeshRenderer>().sharedMaterial = earMat;

                GameObject earR = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(earR.GetComponent<Collider>());
                earR.name = "Accessory_EarR";
                earR.transform.parent = head;
                earR.transform.localPosition = new Vector3(0.35f, 0.45f, 0f);
                earR.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
                earR.GetComponent<MeshRenderer>().sharedMaterial = earMat;
            }
        }
        else if (index == 3) // 神秘巫師
        {
            Color purple = new Color(0.35f, 0.15f, 0.6f);
            setCol(head, skinColor);
            setCol(body, purple); // 法袍
            setCol(armL, purple);
            setCol(armR, purple);
            setCol(legL, new Color(0.2f, 0.1f, 0.35f));
            setCol(legR, new Color(0.2f, 0.1f, 0.35f));

            // 巫師帽
            if (head != null)
            {
                Material wizardMat = new Material(Shader.Find("Standard"));
                wizardMat.color = purple;

                // 帽檐 (Cylinder)
                GameObject brim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(brim.GetComponent<Collider>());
                brim.name = "Accessory_WitchBrim";
                brim.transform.parent = head;
                brim.transform.localPosition = new Vector3(0f, 0.52f, 0f);
                brim.transform.localScale = new Vector3(1.3f, 0.02f, 1.3f);
                brim.GetComponent<MeshRenderer>().sharedMaterial = wizardMat;

                // 帽頂 (Cone-like Cylinder stack)
                GameObject cone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(cone.GetComponent<Collider>());
                cone.name = "Accessory_WitchCone";
                cone.transform.parent = head;
                cone.transform.localPosition = new Vector3(0f, 0.75f, 0f);
                cone.transform.localScale = new Vector3(0.7f, 0.25f, 0.7f);
                cone.GetComponent<MeshRenderer>().sharedMaterial = wizardMat;

                GameObject tip = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(tip.GetComponent<Collider>());
                tip.name = "Accessory_WitchTip";
                tip.transform.parent = head;
                tip.transform.localPosition = new Vector3(0f, 1.05f, -0.05f);
                tip.transform.localRotation = Quaternion.Euler(15f, 0f, 0f);
                tip.transform.localScale = new Vector3(0.3f, 0.2f, 0.3f);
                tip.GetComponent<MeshRenderer>().sharedMaterial = wizardMat;
            }
        }
    }
}

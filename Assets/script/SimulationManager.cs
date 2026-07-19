using UnityEngine;
using TMPro; // 최신 TextMeshPro(TMP) UI 사용 유지
using UnityEngine.UI; // B 타입 Text 및 Toggle 컴포넌트를 위해 유지

public class SimulationManager : MonoBehaviour
{
    [Header("Camera Setting")]
    public UnityEngine.Camera mainCamera;

    [Header("UI Windows")]
    public GameObject inputWindow; // 입력창 Panel

    [Header("UI Inputs")]
    public TMP_Dropdown shapeDropdown;
    public TMP_InputField posXInput, posYInput, posZInput;
    public TMP_InputField scaleXInput, scaleYInput, scaleZInput;
    public TMP_InputField massInput;
    public TMP_InputField bouncinessInput;
    public Toggle gravityToggle;

    [Header("Time Scale UI")]
    public Text timeScaleText; // B 타입(유니티 구버전 순정 Text)

    [Header("Object Material Setting")]
    public Material spawnObjectMaterial;

    private bool isSimulating = false;
    private float currentTimeScale = 1.0f; // 기본 1배속

    void Start()
    {
        Physics.autoSimulation = false;
        inputWindow.SetActive(false);
        UpdateTimeScaleUI();
    }

    void Update()
    {
        // 1. 'A' 키를 누르면 입력창 토글
        if (Input.GetKeyDown(KeyCode.A))
        {
            inputWindow.SetActive(!inputWindow.activeSelf);
        }

        // 2. 입력창이 켜져 있고, 엔터키를 누르면 오브젝트 생성
        if (inputWindow.activeSelf && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
        {
            SpawnObject();
            inputWindow.SetActive(false);
        }

        // 3. 스페이스바를 누르면 시뮬레이션 시작/일시정지 토글
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isSimulating = !isSimulating;
            Debug.Log(isSimulating ? "시뮬레이션 시작" : "시뮬레이션 일시정지");
        }

        // 4. 입력창이 닫혀있고, 'D' 키를 누르면 마우스 포인터 위치의 오브젝트 삭제
        if (!inputWindow.activeSelf && Input.GetKeyDown(KeyCode.D))
        {
            DeleteObjectUnderMouse();
        }

        // 5. 입력창이 닫혀있을 때 Q/E 키로 배속 조절
        if (!inputWindow.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Q)) // Q 키: 배속 감소
            {
                currentTimeScale = Mathf.Max(0f, currentTimeScale - 0.25f);
                UpdateTimeScaleUI();
            }
            if (Input.GetKeyDown(KeyCode.E)) // E 키: 배속 증가
            {
                currentTimeScale = Mathf.Min(4.0f, currentTimeScale + 0.25f);
                UpdateTimeScaleUI();
            }
        }

        if (isSimulating)
        {
            Physics.Simulate(Time.deltaTime * currentTimeScale);
        }
    }

    void UpdateTimeScaleUI()
    {
        Time.timeScale = currentTimeScale;
        if (timeScaleText != null)
        {
            timeScaleText.text = $"시간 배속: {currentTimeScale:F2}x";
        }
    }

    public void SpawnObject()
    {
        PrimitiveType selectedType = PrimitiveType.Cube;
        int shapeIndex = shapeDropdown.value;
        if (shapeIndex == 1) selectedType = PrimitiveType.Sphere;
        else if (shapeIndex == 2) selectedType = PrimitiveType.Cylinder;

        GameObject newObj = GameObject.CreatePrimitive(selectedType);

        if (spawnObjectMaterial != null)
        {
            MeshRenderer renderer = newObj.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.material = spawnObjectMaterial;
            }
        }

        // 위치(XYZ) 설정
        float px = ParseFloat(posXInput.text, 0f);
        float py = ParseFloat(posYInput.text, 0f);
        float pz = ParseFloat(posZInput.text, 0f);
        newObj.transform.position = new Vector3(px, py, pz);

        // 크기(XYZ) 설정
        float sx = ParseFloat(scaleXInput.text, 1f);
        float sy = ParseFloat(scaleYInput.text, 1f);
        float sz = ParseFloat(scaleZInput.text, 1f);
        newObj.transform.localScale = new Vector3(sx, sy, sz);

        // 강체(Rigidbody) 설정
        Rigidbody rb = newObj.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = newObj.AddComponent<Rigidbody>();
        }
        rb.mass = ParseFloat(massInput.text, 1f);
        rb.useGravity = gravityToggle.isOn;

        // 탄성(Bounciness) 설정
        float bounciness = ParseFloat(bouncinessInput.text, 0f);
        bounciness = Mathf.Clamp01(bounciness);

        PhysicsMaterial pm = new PhysicsMaterial();
        pm.bounciness = bounciness;
        pm.bounceCombine = PhysicsMaterialCombine.Maximum;

        Collider col = newObj.GetComponent<Collider>();
        if (col != null)
        {
            col.material = pm;
        }
    }

    void DeleteObjectUnderMouse()
    {
        if (mainCamera == null) return;

        Vector3 mousePos = Input.mousePosition;
        Vector3 viewportPos = mainCamera.ScreenToViewportPoint(mousePos);
        Ray ray = mainCamera.ViewportPointToRay(viewportPos);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            GameObject clickedObj = hit.collider.gameObject;

            if (clickedObj.GetComponent<Rigidbody>() != null)
            {
                Destroy(clickedObj);
                Debug.Log($"{clickedObj.name} 오브젝트가 정상적으로 삭제되었습니다.");
            }
        }
    }

    float ParseFloat(string text, float defaultValue)
    {
        if (float.TryParse(text, out float result))
        {
            return result;
        }
        return defaultValue;
    }
}
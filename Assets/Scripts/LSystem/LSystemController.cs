using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class LSystemController : MonoBehaviour
{
    [Header("Presets")]
    [SerializeField] private LSystemConfig[] _presets;

    [Header("Renderer")]
    public LSystemRenderer2D renderer2D;

    [Header("Parameter Steps")]
    public float angleStep = 5f;
    public float lengthStep = 0.1f;

    [Header("Runtime State")]
    public int currentPresetIndex = 0;
    public int currentIterations = 0;
    public float currentAngle;
    public float currentStepLength;

    [Header("Camera Auto-Framing")]
    public bool autoFrameOnRegenerate = true;
    public Camera targetCamera;
    public float cameraPadding = 1.2f;

    [Header("UI")]
    public TextMeshProUGUI infoText;

    [Header("UI Controls")]
    public Slider iterationSlider;
    public Slider angleSlider;
    public Slider stepSlider;


    LSystemConfig CurrentPreset =>
        (_presets != null && _presets.Length > 0 &&
         currentPresetIndex >= 0 &&
         currentPresetIndex < _presets.Length)
        ? _presets[currentPresetIndex]
        : null;


    void Start()
    {
        if (!renderer2D)
            renderer2D = FindFirstObjectByType<LSystemRenderer2D>();

        if (!targetCamera)
            targetCamera = Camera.main;

        LoadPreset(0);
        UpdateInfoUI();
        SyncSlidersFromState();

    }


    void Update()
    {
        HandlePresetHotkeys();
        HandleIterationHotkeys();
        HandleAngleAndLengthHotkeys();
        HandleSliderInput();
    }



    void HandlePresetHotkeys()
    {
        // Number keys 1–8 → presets 0–7
        for (int i = 0; i < 8; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                LoadPreset(i);
            }
        }
    }


    void HandleIterationHotkeys()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentIterations++;
            Regenerate();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            currentIterations = Mathf.Max(0, currentIterations - 1);
            Regenerate();
        }
    }


    void HandleAngleAndLengthHotkeys()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            currentAngle -= angleStep;
            Regenerate();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            currentAngle += angleStep;
            Regenerate();
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            currentStepLength = Mathf.Max(0.01f, currentStepLength - lengthStep);
            Regenerate();
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            currentStepLength += lengthStep;
            Regenerate();
        }
    }
        void HandleSliderInput()
    {
        // Iterations
        if (iterationSlider)
        {
            int sliderIter = Mathf.RoundToInt(iterationSlider.value);
            if (sliderIter != currentIterations)
            {
                currentIterations = Mathf.Max(0, sliderIter);
                Regenerate();
            }
        }

        // Angle
        if (angleSlider)
        {
            float sliderAngle = angleSlider.value;
            if (Mathf.Abs(sliderAngle - currentAngle) > 0.0001f)
            {
                currentAngle = sliderAngle;
                Regenerate();
            }
        }

        // Step length
        if (stepSlider)
        {
            float sliderStep = stepSlider.value;
            if (Mathf.Abs(sliderStep - currentStepLength) > 0.0001f)
            {
                currentStepLength = Mathf.Max(0.01f, sliderStep);
                Regenerate();
            }
        }
    }

    void SyncSlidersFromState()
    {
        if (iterationSlider)
        {
            iterationSlider.SetValueWithoutNotify(currentIterations);
        }

        if (angleSlider)
        {
            angleSlider.SetValueWithoutNotify(currentAngle);
        }

        if (stepSlider)
        {
            stepSlider.SetValueWithoutNotify(currentStepLength);
        }
    }


    void LoadPreset(int index)
    {
        if (_presets == null || _presets.Length == 0)
        {
            Debug.LogWarning("[LSystemController] No presets assigned.");
            return;
        }

        if (index < 0 || index >= _presets.Length)
        {
            Debug.LogWarning($"[LSystemController] Invalid preset index {index}.");
            return;
        }

        currentPresetIndex = index;

        var preset = CurrentPreset;
        if (!preset)
        {
            Debug.LogWarning($"[LSystemController] Preset {index} is null.");
            return;
        }

        currentIterations = Mathf.Max(0, preset.defaultIterations);
        currentAngle      = preset.angle;
        currentStepLength = preset.stepLength;
        SyncSlidersFromState();

        Debug.Log($"Loaded preset {preset.systemName} with {currentIterations} iterations");

        Regenerate();
    }


    void Regenerate()
    {
        var preset = CurrentPreset;
        if (!preset || !renderer2D) return;

        var ruleDict = preset.BuildRuleDictionary();
        string commands = LSystemGenerator.Generate(preset.axiom, ruleDict, currentIterations);

        renderer2D.Render(commands, currentAngle, currentStepLength);

        AutoFrameCamera();
        UpdateInfoUI();
    }


    // --- CAMERA AUTO-ZOOM (older “jumpy” version that worked reliably) ---
    void AutoFrameCamera()
    {
        if (!autoFrameOnRegenerate) return;
        if (!targetCamera || !renderer2D) return;

        // Find ALL current line renderers under the renderer object
        LineRenderer[] lines = renderer2D.GetComponentsInChildren<LineRenderer>();
        if (lines == null || lines.Length == 0) return;

        Bounds b = lines[0].bounds;
        for (int i = 1; i < lines.Length; i++)
            b.Encapsulate(lines[i].bounds);

        // Move camera to center
        Vector3 center = b.center;
        Vector3 camPos = targetCamera.transform.position;
        targetCamera.transform.position = new Vector3(center.x, center.y, camPos.z);

        // Adjust zoom
        float height = b.size.y;
        float width  = b.size.x;
        float aspect = targetCamera.aspect;

        float sizeFromHeight = height * 0.5f;
        float sizeFromWidth  = (width * 0.5f) / Mathf.Max(aspect, 0.01f);

        float newSize = Mathf.Max(sizeFromHeight, sizeFromWidth);
        newSize *= cameraPadding;

        targetCamera.orthographicSize = Mathf.Max(newSize, 0.1f);
    }


    // --- UI TEXT ---
    void UpdateInfoUI()
    {
        if (!infoText) return;

        var preset = CurrentPreset;

        infoText.text =
            $"Preset: {preset.systemName}\n" +
            $"Iterations: {currentIterations}\n" +
            $"Angle: {currentAngle:F1}°\n" +
            $"Step: {currentStepLength:F2}\n\n" +
            "[1–8] Presets   [↑/↓] Iter\n" +
            "[Q/E] Angle     [A/D] Step";
    }
        // Called by Iteration slider
    public void OnIterationSliderChanged(float value)
    {
        currentIterations = Mathf.Max(0, Mathf.RoundToInt(value));
        Regenerate();
    }

    // Called by Angle slider
    public void OnAngleSliderChanged(float value)
    {
        currentAngle = value;
        Regenerate();
    }

    // Called by Step slider
    public void OnStepSliderChanged(float value)
    {
        currentStepLength = Mathf.Max(0.01f, value);
        Regenerate();
    }
        public void OnPresetButtonPressed(int index)
    {
        LoadPreset(index);
    }


}

using UnityEngine;
using UnityEngine.UI;

public class WebGLForceLandscape : MonoBehaviour
{
    [Header("WebGL Landscape Settings")]
    [Tooltip("Force landscape orientation (true=always landscape, false=always portrait)")]
    public bool forceLandscape = true;

    [Tooltip("Check this if you want to allow both landscape orientations (left/right)")]
    public bool allowBothOrientations = false;

    [Tooltip("Minimum landscape width/height ratio (default 1.2 = width > height)")]
    public float minLandscapeRatio = 1.2f;

    private bool isLandscape = true;
    private Vector2 lastScreenSize;

    void Awake()
    {
#if UNITY_WEBGL
        // Initialize for WebGL
        lastScreenSize = new Vector2(Screen.width, Screen.height);
        CheckAndForceOrientation();

        // Keep this object alive across scenes
        DontDestroyOnLoad(gameObject);
#endif
    }

    void Start()
    {
#if UNITY_WEBGL
        // Double-check on start
        CheckAndForceOrientation();
#endif
    }

    void Update()
    {
#if UNITY_WEBGL
        // Check if screen size changed
        if (Screen.width != lastScreenSize.x || Screen.height != lastScreenSize.y)
        {
            lastScreenSize = new Vector2(Screen.width, Screen.height);
            CheckAndForceOrientation();
        }

        // Debug hotkey
        if (Input.GetKeyDown(KeyCode.L))
        {
            ToggleDebugInfo();
        }
#endif
    }

    void CheckAndForceOrientation()
    {
#if UNITY_WEBGL
        if (!forceLandscape) return;

        float aspectRatio = (float)Screen.width / Screen.height;
        isLandscape = aspectRatio >= 1.0f;

        // If in portrait but should be landscape, show warning/rotate UI
        if (!isLandscape || aspectRatio < minLandscapeRatio)
        {
            ShowLandscapeWarning();
        }
        else
        {
            HideLandscapeWarning();
        }
#endif
    }

    void ShowLandscapeWarning()
    {
        // Create or show a UI warning
        GameObject warning = GameObject.Find("LandscapeWarning");

        if (warning == null)
        {
            // Create warning UI
            CreateLandscapeWarningUI();
        }
        else if (!warning.activeSelf)
        {
            warning.SetActive(true);
        }

        Debug.LogWarning("⚠️ Please rotate your device to landscape mode for the best experience!");
    }

    void HideLandscapeWarning()
    {
        GameObject warning = GameObject.Find("LandscapeWarning");
        if (warning != null && warning.activeSelf)
        {
            warning.SetActive(false);
        }
    }

    void CreateLandscapeWarningUI()
    {
        // Create a simple UI warning for portrait mode
        GameObject canvasObj = GameObject.Find("LandscapeWarningCanvas");

        if (canvasObj == null)
        {
            canvasObj = new GameObject("LandscapeWarningCanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999; // Highest priority

            CanvasScaler scaler = canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            // Create warning panel
            GameObject panel = new GameObject("LandscapeWarning");
            panel.transform.SetParent(canvasObj.transform);

            UnityEngine.UI.Image img = panel.AddComponent<UnityEngine.UI.Image>();
            img.color = new Color(0, 0, 0, 0.9f);

            RectTransform rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            // Add text
            GameObject textObj = new GameObject("WarningText");
            textObj.transform.SetParent(panel.transform);

            UnityEngine.UI.Text text = textObj.AddComponent<UnityEngine.UI.Text>();
            text.text = "📱 Please rotate your device to landscape mode!\n\n" +
                       "This game is designed for landscape orientation.";
            text.color = Color.white;
            text.fontSize = 40;
            text.alignment = TextAnchor.MiddleCenter;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            RectTransform textRt = textObj.GetComponent<RectTransform>();
            textRt.anchorMin = new Vector2(0.1f, 0.1f);
            textRt.anchorMax = new Vector2(0.9f, 0.9f);
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;

            // Add rotation icon
            GameObject iconObj = new GameObject("RotationIcon");
            iconObj.transform.SetParent(panel.transform);

            UnityEngine.UI.Text iconText = iconObj.AddComponent<UnityEngine.UI.Text>();
            iconText.text = "↻";
            iconText.color = Color.yellow;
            iconText.fontSize = 100;
            iconText.alignment = TextAnchor.MiddleCenter;
            iconText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            RectTransform iconRt = iconObj.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.4f, 0.6f);
            iconRt.anchorMax = new Vector2(0.6f, 0.8f);
            iconRt.offsetMin = Vector2.zero;
            iconRt.offsetMax = Vector2.zero;

            DontDestroyOnLoad(canvasObj);
        }
    }

    void ToggleDebugInfo()
    {
        Debug.Log($"Screen: {Screen.width}x{Screen.height}, " +
                 $"Ratio: {(float)Screen.width / Screen.height:F2}, " +
                 $"Landscape: {isLandscape}");
    }

    // Public method to check if currently in landscape
    public bool IsInLandscape()
    {
        return isLandscape && ((float)Screen.width / Screen.height) >= minLandscapeRatio;
    }

    // Public method to get current aspect ratio
    public float GetAspectRatio()
    {
        return (float)Screen.width / Screen.height;
    }

    // Editor visualization
#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        GUIStyle style = new GUIStyle();
        style.normal.textColor = Color.cyan;
        style.fontSize = 10;

        UnityEditor.Handles.Label(transform.position + Vector3.up * 1.5f,
            "🌐 WebGL Landscape Enforcer\n" +
            (forceLandscape ? "Forcing Landscape" : "Normal"), style);
    }
#endif
}
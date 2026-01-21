using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// Displays facial landmark points as overlays on the webcam feed
/// </summary>
public class LandmarkDisplayOverlay : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private bool showLandmarks = true;
    [SerializeField] private Color landmarkColor = Color.green;
    [SerializeField] private float landmarkSize = 10f;
    
    [Header("References")]
    public RawImage webcamDisplay;
    public FacialLandmarkTracker landmarkTracker;
    
    private Dictionary<string, GameObject> landmarkObjects = new Dictionary<string, GameObject>();
    private RectTransform overlayRect;
    
    void Start()
    {
        // Find webcam display if not assigned
        if (webcamDisplay == null)
        {
            GameObject displayObj = GameObject.Find("WebcamDisplay");
            if (displayObj != null)
            {
                webcamDisplay = displayObj.GetComponent<RawImage>();
            }
        }
        
        // Find landmark tracker if not assigned
        if (landmarkTracker == null)
        {
            landmarkTracker = FindObjectOfType<FacialLandmarkTracker>();
        }
        
        // Create overlay container
        if (webcamDisplay != null)
        {
            CreateOverlayContainer();
            CreateLandmarkObjects();
        }
    }
    
    void CreateOverlayContainer()
    {
        GameObject overlayObj = new GameObject("LandmarkOverlay");
        overlayObj.transform.SetParent(webcamDisplay.transform, false);
        
        overlayRect = overlayObj.AddComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.sizeDelta = Vector2.zero;
        overlayRect.anchoredPosition = Vector2.zero;
    }
    
    void CreateLandmarkObjects()
    {
        string[] landmarks = { "LeftEye", "RightEye", "Nose", "Mouth", "LeftEyebrow", "RightEyebrow", "LeftCheek", "RightCheek" };
        
        foreach (string landmark in landmarks)
        {
            GameObject point = new GameObject($"Landmark_{landmark}");
            point.transform.SetParent(overlayRect, false);
            
            RectTransform rect = point.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(landmarkSize, landmarkSize);
            rect.anchoredPosition = Vector2.zero;
            
            Image img = point.AddComponent<Image>();
            img.color = landmarkColor;
            
            // Create circle sprite
            Texture2D tex = CreateCircleTexture((int)landmarkSize, (int)landmarkSize, landmarkColor);
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, landmarkSize, landmarkSize), new Vector2(0.5f, 0.5f));
            img.sprite = sprite;
            
            point.SetActive(showLandmarks);
            landmarkObjects[landmark] = point;
        }
    }
    
    void Update()
    {
        if (!showLandmarks || landmarkTracker == null || webcamDisplay == null) return;
        
        UpdateLandmarkPositions();
    }
    
    void UpdateLandmarkPositions()
    {
        RectTransform displayRect = webcamDisplay.rectTransform;
        
        foreach (var kvp in landmarkObjects)
        {
            string landmarkName = kvp.Key;
            GameObject landmarkObj = kvp.Value;
            
            if (landmarkObj == null) continue;
            
            Vector2 landmarkPos = landmarkTracker.GetLandmark(landmarkName);
            
            // Convert normalized position to screen space within webcam display
            Vector2 localPos = new Vector2(
                (landmarkPos.x - 0.5f) * displayRect.rect.width,
                (0.5f - landmarkPos.y) * displayRect.rect.height
            );
            
            landmarkObj.GetComponent<RectTransform>().anchoredPosition = localPos;
            
            // Show/hide based on whether landmark is detected
            bool isDetected = landmarkPos != Vector2.zero;
            landmarkObj.SetActive(isDetected && showLandmarks);
        }
    }
    
    Texture2D CreateCircleTexture(int width, int height, Color color)
    {
        Texture2D texture = new Texture2D(width, height);
        Vector2 center = new Vector2(width / 2f, height / 2f);
        float radius = Mathf.Min(width, height) / 2f;
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                if (distance <= radius)
                {
                    texture.SetPixel(x, y, color);
                }
                else
                {
                    texture.SetPixel(x, y, Color.clear);
                }
            }
        }
        
        texture.Apply();
        return texture;
    }
    
    /// <summary>
    /// Toggle landmark display
    /// </summary>
    public void ToggleLandmarks()
    {
        showLandmarks = !showLandmarks;
        foreach (var obj in landmarkObjects.Values)
        {
            if (obj != null)
            {
                obj.SetActive(showLandmarks);
            }
        }
    }
}

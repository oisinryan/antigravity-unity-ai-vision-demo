using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI component to display AI vision information and detected objects
/// </summary>
public class AIVisionUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Text detectionCountText;
    [SerializeField] private Text statusText;
    [SerializeField] private RawImage visionFeedImage;
    [SerializeField] private GameObject detectedObjectPanel;
    [SerializeField] private Transform detectedObjectListParent;
    
    [Header("Prefabs")]
    [SerializeField] private GameObject detectedObjectItemPrefab;
    
    private AIVisionSystem visionSystem;
    
    void Start()
    {
        visionSystem = FindObjectOfType<AIVisionSystem>();
        
        if (visionSystem == null)
        {
            Debug.LogError("AIVisionSystem not found in scene!");
            enabled = false;
            return;
        }
        
        // Update UI every frame
        InvokeRepeating(nameof(UpdateUI), 0f, 0.1f);
    }
    
    void UpdateUI()
    {
        if (visionSystem == null) return;
        
        var detectedObjects = visionSystem.GetDetectedObjects();
        
        // Update detection count
        if (detectionCountText != null)
        {
            detectionCountText.text = $"Detected Objects: {detectedObjects.Count}";
        }
        
        // Update status
        if (statusText != null)
        {
            if (detectedObjects.Count > 0)
            {
                statusText.text = $"Status: Tracking {detectedObjects.Count} object(s)";
                statusText.color = Color.green;
            }
            else
            {
                statusText.text = "Status: Searching...";
                statusText.color = Color.yellow;
            }
        }
        
        // Update vision feed
        if (visionFeedImage != null)
        {
            Texture2D visionTexture = visionSystem.GetCameraTexture();
            if (visionTexture != null)
            {
                visionFeedImage.texture = visionTexture;
            }
        }
        
        // Update detected objects list
        UpdateDetectedObjectsList(detectedObjects);
    }
    
    void UpdateDetectedObjectsList(System.Collections.Generic.List<AIVisionSystem.DetectedObject> detectedObjects)
    {
        if (detectedObjectListParent == null || detectedObjectItemPrefab == null) return;
        
        // Clear existing items
        foreach (Transform child in detectedObjectListParent)
        {
            Destroy(child.gameObject);
        }
        
        // Create items for each detected object
        foreach (var obj in detectedObjects)
        {
            GameObject item = Instantiate(detectedObjectItemPrefab, detectedObjectListParent);
            Text itemText = item.GetComponentInChildren<Text>();
            if (itemText != null)
            {
                itemText.text = $"{obj.obj.name}\nDistance: {obj.distance:F1}m\nTag: {obj.tag}";
            }
        }
    }
}

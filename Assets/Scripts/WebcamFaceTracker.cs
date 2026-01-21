using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Webcam face tracker that detects face position and tracks it
/// </summary>
public class WebcamFaceTracker : MonoBehaviour
{
    [Header("Webcam Settings")]
    [SerializeField] private int requestedWidth = 640;
    [SerializeField] private int requestedHeight = 480;
    [SerializeField] private int requestedFPS = 30;
    
    [Header("Face Detection Settings")]
    [SerializeField] private float detectionSensitivity = 0.5f;
    [SerializeField] private float smoothingSpeed = 5f;
    
    [Header("UI References")]
    public RawImage webcamDisplay;
    public RectTransform faceIndicator;
    
    public WebCamTexture webcamTexture;
    private Texture2D processedTexture;
    private Vector2 detectedFacePosition = Vector2.zero;
    private Vector2 smoothedFacePosition = Vector2.zero;
    private bool isTracking = false;
    
    void Start()
    {
        InitializeWebcam();
    }
    
    void InitializeWebcam()
    {
        // Get available webcams
        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("No webcam devices found!");
            return;
        }
        
        // Use first available webcam
        WebCamDevice device = WebCamTexture.devices[0];
        Debug.Log($"Using webcam: {device.name}");
        
        // Create webcam texture
        webcamTexture = new WebCamTexture(device.name, requestedWidth, requestedHeight, requestedFPS);
        webcamTexture.Play();
        
        // Create processed texture
        processedTexture = new Texture2D(webcamTexture.width, webcamTexture.height);
        
        // Setup UI display
        if (webcamDisplay != null)
        {
            webcamDisplay.texture = webcamTexture;
        }
        
        Debug.Log($"Webcam initialized: {webcamTexture.width}x{webcamTexture.height}");
    }
    
    void Update()
    {
        if (webcamTexture == null || !webcamTexture.isPlaying) return;
        
        // Simple face detection using brightness/color analysis
        DetectFace();
        
        // Smooth face position
        smoothedFacePosition = Vector2.Lerp(smoothedFacePosition, detectedFacePosition, Time.deltaTime * smoothingSpeed);
        
        // Update face indicator
        if (faceIndicator != null && webcamDisplay != null)
        {
            RectTransform displayRect = webcamDisplay.rectTransform;
            Vector2 localPos = new Vector2(
                (smoothedFacePosition.x - 0.5f) * displayRect.rect.width,
                (0.5f - smoothedFacePosition.y) * displayRect.rect.height
            );
            faceIndicator.anchoredPosition = localPos;
            faceIndicator.gameObject.SetActive(isTracking);
        }
    }
    
    void DetectFace()
    {
        if (webcamTexture == null || !webcamTexture.isPlaying) return;
        
        // Simple face detection using center-weighted brightness analysis
        // This is a simplified approach - for real face detection, use OpenCV or ML
        Color[] pixels = webcamTexture.GetPixels();
        int width = webcamTexture.width;
        int height = webcamTexture.height;
        
        float centerX = 0f;
        float centerY = 0f;
        float totalWeight = 0f;
        
        // Analyze center region (where faces typically are)
        int centerRegionWidth = width / 2;
        int centerRegionHeight = height / 2;
        int startX = width / 4;
        int startY = height / 4;
        
        for (int y = startY; y < startY + centerRegionHeight; y++)
        {
            for (int x = startX; x < startX + centerRegionWidth; x++)
            {
                int index = y * width + x;
                if (index >= 0 && index < pixels.Length)
                {
                    Color pixel = pixels[index];
                    // Skin tone detection (simplified)
                    float skinLikelihood = GetSkinToneLikelihood(pixel);
                    
                    if (skinLikelihood > detectionSensitivity)
                    {
                        float weight = skinLikelihood;
                        centerX += x * weight;
                        centerY += y * weight;
                        totalWeight += weight;
                    }
                }
            }
        }
        
        if (totalWeight > 0)
        {
            detectedFacePosition = new Vector2(centerX / totalWeight / width, centerY / totalWeight / height);
            isTracking = true;
        }
        else
        {
            // Fallback to center if no face detected
            detectedFacePosition = new Vector2(0.5f, 0.5f);
            isTracking = false;
        }
    }
    
    float GetSkinToneLikelihood(Color color)
    {
        // Simple skin tone detection based on RGB ratios
        float r = color.r;
        float g = color.g;
        float b = color.b;
        
        // Skin tones typically have: R > G > B, and R is relatively high
        if (r > 0.3f && g > 0.2f && b > 0.15f && r > g && g > b)
        {
            float skinScore = (r - g) * (g - b) * r;
            return Mathf.Clamp01(skinScore * 2f);
        }
        
        return 0f;
    }
    
    /// <summary>
    /// Get the current detected face position (normalized 0-1)
    /// </summary>
    public Vector2 GetFacePosition()
    {
        return smoothedFacePosition;
    }
    
    /// <summary>
    /// Check if face is currently being tracked
    /// </summary>
    public bool IsTracking()
    {
        return isTracking;
    }
    
    void OnDestroy()
    {
        if (webcamTexture != null && webcamTexture.isPlaying)
        {
            webcamTexture.Stop();
        }
        
        if (processedTexture != null)
        {
            Destroy(processedTexture);
        }
    }
}

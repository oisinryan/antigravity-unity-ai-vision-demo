using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Advanced face tracking with facial landmark detection
/// Detects eyes, nose, mouth, and other key facial features
/// </summary>
public class FacialLandmarkTracker : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float eyeDetectionSensitivity = 0.3f;
    [SerializeField] private float mouthDetectionSensitivity = 0.3f;
    [SerializeField] private float smoothingFactor = 0.8f;
    
    [Header("Landmark Display")]
    [SerializeField] private bool showLandmarks = true;
    [SerializeField] private GameObject landmarkPrefab;
    [SerializeField] private Color landmarkColor = Color.green;
    
    private WebCamTexture webcamTexture;
    private Dictionary<string, Vector2> landmarks = new Dictionary<string, Vector2>();
    private Dictionary<string, Vector2> smoothedLandmarks = new Dictionary<string, Vector2>();
    private List<GameObject> landmarkObjects = new List<GameObject>();
    
    // Rotation tracking
    private float headRotationZ = 0f; // Tilt (left/right)
    private float headRotationY = 0f; // Yaw (left/right turn)
    private float smoothedRotationZ = 0f;
    private float smoothedRotationY = 0f;
    
    // Landmark keys
    private readonly string[] landmarkKeys = {
        "LeftEye", "RightEye", "Nose", "Mouth", 
        "LeftEyebrow", "RightEyebrow", "LeftCheek", "RightCheek"
    };
    
    void Start()
    {
        // Get webcam texture from WebcamFaceTracker
        WebcamFaceTracker tracker = FindObjectOfType<WebcamFaceTracker>();
        if (tracker != null)
        {
            webcamTexture = tracker.webcamTexture;
        }
        
        // Initialize landmarks
        foreach (string key in landmarkKeys)
        {
            landmarks[key] = Vector2.zero;
            smoothedLandmarks[key] = Vector2.zero;
        }
        
        // Create landmark display objects
        if (showLandmarks)
        {
            CreateLandmarkObjects();
        }
    }
    
    void Update()
    {
        if (webcamTexture == null || !webcamTexture.isPlaying) return;
        
        DetectFacialLandmarks();
        UpdateLandmarkDisplay();
    }
    
    void DetectFacialLandmarks()
    {
        if (webcamTexture == null) return;
        
        Color[] pixels = webcamTexture.GetPixels();
        int width = webcamTexture.width;
        int height = webcamTexture.height;
        
        // Detect face center (using skin tone)
        Vector2 faceCenter = DetectFaceCenter(pixels, width, height);
        
        if (faceCenter == Vector2.zero) return;
        
        // Detect eyes (darker regions in upper face)
        Vector2 leftEye = DetectEye(pixels, width, height, faceCenter, -1); // Left side
        Vector2 rightEye = DetectEye(pixels, width, height, faceCenter, 1); // Right side
        
        // Detect nose (center of face, below eyes)
        Vector2 nose = new Vector2(faceCenter.x, faceCenter.y - 0.05f);
        
        // Detect mouth (below nose, darker region)
        Vector2 mouth = DetectMouth(pixels, width, height, faceCenter);
        
        // Detect eyebrows (above eyes)
        Vector2 leftEyebrow = new Vector2(leftEye.x, leftEye.y + 0.08f);
        Vector2 rightEyebrow = new Vector2(rightEye.x, rightEye.y + 0.08f);
        
        // Detect cheeks (sides of face)
        Vector2 leftCheek = new Vector2(faceCenter.x - 0.15f, faceCenter.y);
        Vector2 rightCheek = new Vector2(faceCenter.x + 0.15f, faceCenter.y);
        
        // Update landmarks with smoothing
        UpdateLandmark("LeftEye", leftEye);
        UpdateLandmark("RightEye", rightEye);
        UpdateLandmark("Nose", nose);
        UpdateLandmark("Mouth", mouth);
        UpdateLandmark("LeftEyebrow", leftEyebrow);
        UpdateLandmark("RightEyebrow", rightEyebrow);
        UpdateLandmark("LeftCheek", leftCheek);
        UpdateLandmark("RightCheek", rightCheek);
        
        // Calculate head rotation
        CalculateHeadRotation(leftEye, rightEye, nose, mouth);
    }
    
    void CalculateHeadRotation(Vector2 leftEye, Vector2 rightEye, Vector2 nose, Vector2 mouth)
    {
        // Calculate tilt (Z rotation) based on eye positions
        if (leftEye != Vector2.zero && rightEye != Vector2.zero)
        {
            Vector2 eyeVector = rightEye - leftEye;
            // Calculate angle from horizontal
            headRotationZ = Mathf.Atan2(eyeVector.y, eyeVector.x) * Mathf.Rad2Deg;
            // Normalize to -45 to 45 degrees
            headRotationZ = Mathf.Clamp(headRotationZ, -45f, 45f);
        }
        
        // Calculate yaw (Y rotation) based on nose position relative to eye center
        if (leftEye != Vector2.zero && rightEye != Vector2.zero && nose != Vector2.zero)
        {
            Vector2 eyeCenter = (leftEye + rightEye) / 2f;
            Vector2 noseOffset = nose - eyeCenter;
            
            // If nose is shifted left, head is turned right (positive Y rotation)
            // If nose is shifted right, head is turned left (negative Y rotation)
            headRotationY = noseOffset.x * 60f; // Scale factor for rotation
            headRotationY = Mathf.Clamp(headRotationY, -45f, 45f);
        }
        
        // Smooth rotation
        smoothedRotationZ = Mathf.Lerp(smoothedRotationZ, headRotationZ, Time.deltaTime * 5f);
        smoothedRotationY = Mathf.Lerp(smoothedRotationY, headRotationY, Time.deltaTime * 5f);
    }
    
    /// <summary>
    /// Get head rotation (tilt) in degrees
    /// </summary>
    public float GetHeadRotationZ()
    {
        return smoothedRotationZ;
    }
    
    /// <summary>
    /// Get head yaw rotation in degrees
    /// </summary>
    public float GetHeadRotationY()
    {
        return smoothedRotationY;
    }
    
    /// <summary>
    /// Get head rotation as Quaternion
    /// </summary>
    public Quaternion GetHeadRotation()
    {
        return Quaternion.Euler(0, smoothedRotationY, smoothedRotationZ);
    }
    
    Vector2 DetectFaceCenter(Color[] pixels, int width, int height)
    {
        float centerX = 0f;
        float centerY = 0f;
        float totalWeight = 0f;
        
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
                    float skinLikelihood = GetSkinToneLikelihood(pixels[index]);
                    if (skinLikelihood > 0.3f)
                    {
                        centerX += x * skinLikelihood;
                        centerY += y * skinLikelihood;
                        totalWeight += skinLikelihood;
                    }
                }
            }
        }
        
        if (totalWeight > 0)
        {
            return new Vector2(centerX / totalWeight / width, centerY / totalWeight / height);
        }
        
        return Vector2.zero;
    }
    
    Vector2 DetectEye(Color[] pixels, int width, int height, Vector2 faceCenter, int side)
    {
        int centerX = (int)(faceCenter.x * width);
        int centerY = (int)(faceCenter.y * height);
        
        int eyeRegionWidth = width / 8;
        int eyeRegionHeight = height / 10;
        int eyeX = centerX + (side * width / 6);
        int eyeY = centerY - height / 8;
        
        float darkestX = eyeX;
        float darkestY = eyeY;
        float darkestValue = 1f;
        float threshold = eyeDetectionSensitivity;
        
        for (int y = eyeY - eyeRegionHeight; y < eyeY + eyeRegionHeight; y++)
        {
            for (int x = eyeX - eyeRegionWidth; x < eyeX + eyeRegionWidth; x++)
            {
                if (x >= 0 && x < width && y >= 0 && y < height)
                {
                    int index = y * width + x;
                    if (index >= 0 && index < pixels.Length)
                    {
                        Color pixel = pixels[index];
                        float brightness = (pixel.r + pixel.g + pixel.b) / 3f;
                        
                        // Use eyeDetectionSensitivity as threshold
                        if (brightness < darkestValue && brightness < threshold)
                        {
                            darkestValue = brightness;
                            darkestX = x;
                            darkestY = y;
                        }
                    }
                }
            }
        }
        
        return new Vector2(darkestX / width, darkestY / height);
    }
    
    Vector2 DetectMouth(Color[] pixels, int width, int height, Vector2 faceCenter)
    {
        int centerX = (int)(faceCenter.x * width);
        int centerY = (int)(faceCenter.y * height);
        
        int mouthX = centerX;
        int mouthY = centerY + height / 8;
        int mouthRegionWidth = width / 6;
        int mouthRegionHeight = height / 15;
        
        float darkestX = mouthX;
        float darkestY = mouthY;
        float darkestValue = 1f;
        float threshold = mouthDetectionSensitivity;
        
        for (int y = mouthY - mouthRegionHeight; y < mouthY + mouthRegionHeight; y++)
        {
            for (int x = mouthX - mouthRegionWidth; x < mouthX + mouthRegionWidth; x++)
            {
                if (x >= 0 && x < width && y >= 0 && y < height)
                {
                    int index = y * width + x;
                    if (index >= 0 && index < pixels.Length)
                    {
                        Color pixel = pixels[index];
                        float brightness = (pixel.r + pixel.g + pixel.b) / 3f;
                        
                        // Use mouthDetectionSensitivity as threshold
                        // Mouth is typically darker (red/pink)
                        if (brightness < darkestValue && brightness < threshold && pixel.r > pixel.g)
                        {
                            darkestValue = brightness;
                            darkestX = x;
                            darkestY = y;
                        }
                    }
                }
            }
        }
        
        return new Vector2(darkestX / width, darkestY / height);
    }
    
    float GetSkinToneLikelihood(Color color)
    {
        float r = color.r;
        float g = color.g;
        float b = color.b;
        
        if (r > 0.3f && g > 0.2f && b > 0.15f && r > g && g > b)
        {
            float skinScore = (r - g) * (g - b) * r;
            return Mathf.Clamp01(skinScore * 2f);
        }
        
        return 0f;
    }
    
    void UpdateLandmark(string key, Vector2 position)
    {
        if (landmarks.ContainsKey(key))
        {
            // Smooth the landmark position
            smoothedLandmarks[key] = Vector2.Lerp(
                smoothedLandmarks[key],
                position,
                1f - smoothingFactor
            );
            landmarks[key] = position;
        }
    }
    
    void CreateLandmarkObjects()
    {
        // Create landmark display objects
        foreach (string key in landmarkKeys)
        {
            GameObject landmarkObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            landmarkObj.name = $"Landmark_{key}";
            landmarkObj.transform.localScale = Vector3.one * 0.02f;
            
            // Create material
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = landmarkColor;
            landmarkObj.GetComponent<Renderer>().material = mat;
            
            landmarkObj.SetActive(false);
            landmarkObjects.Add(landmarkObj);
        }
    }
    
    void UpdateLandmarkDisplay()
    {
        if (!showLandmarks || webcamTexture == null) return;
        
        // Display landmarks on webcam feed (would need UI overlay)
        // For now, we'll store positions for use by smiley face
    }
    
    /// <summary>
    /// Get a specific landmark position (normalized 0-1)
    /// </summary>
    public Vector2 GetLandmark(string landmarkName)
    {
        if (smoothedLandmarks.ContainsKey(landmarkName))
        {
            return smoothedLandmarks[landmarkName];
        }
        return Vector2.zero;
    }
    
    /// <summary>
    /// Get all landmarks
    /// </summary>
    public Dictionary<string, Vector2> GetAllLandmarks()
    {
        return new Dictionary<string, Vector2>(smoothedLandmarks);
    }
    
    /// <summary>
    /// Get eye positions
    /// </summary>
    public Vector2 GetLeftEye() => GetLandmark("LeftEye");
    public Vector2 GetRightEye() => GetLandmark("RightEye");
    
    /// <summary>
    /// Get mouth position
    /// </summary>
    public Vector2 GetMouth() => GetLandmark("Mouth");
    
    /// <summary>
    /// Get eyebrow positions
    /// </summary>
    public Vector2 GetLeftEyebrow() => GetLandmark("LeftEyebrow");
    public Vector2 GetRightEyebrow() => GetLandmark("RightEyebrow");
}

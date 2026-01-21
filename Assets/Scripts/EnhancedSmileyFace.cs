using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// Enhanced smiley face that responds to facial landmarks from webcam
/// </summary>
public class EnhancedSmileyFace : MonoBehaviour
{
    [Header("Tracking")]
    public FacialLandmarkTracker landmarkTracker;
    public WebcamFaceTracker faceTracker;
    
    [Header("Face Parts")]
    public Image faceCircle;
    public Image leftEye;
    public Image rightEye;
    public Image mouth;
    public Image leftEyebrow;
    public Image rightEyebrow;
    public Image nose;
    public Image leftHand;
    public Image rightHand;
    
    [Header("Settings")]
    [SerializeField] private float followSpeed = 5f;
    [SerializeField] private float eyeScaleMin = 0.3f;
    [SerializeField] private float eyeScaleMax = 1.5f;
    [SerializeField] private float mouthOpenMax = 1.5f;
    [SerializeField] private bool showNose = true;
    [SerializeField] private bool rotateWithHead = true;
    [SerializeField] private float rotationSmoothing = 5f;
    [SerializeField] private float maxRotationZ = 45f; // Max tilt angle
    [SerializeField] private float maxRotationY = 45f; // Max yaw angle
    
    [Header("Landmark Display")]
    [SerializeField] private bool showLandmarkPoints = true;
    [SerializeField] private GameObject landmarkPointPrefab;
    
    private RectTransform rectTransform;
    private Vector2 baseLeftEyePos;
    private Vector2 baseRightEyePos;
    private Vector2 baseMouthPos;
    private Vector2 baseLeftEyebrowPos;
    private Vector2 baseRightEyebrowPos;
    private Vector2 baseLeftHandPos;
    private Vector2 baseRightHandPos;
    private List<GameObject> landmarkPoints = new List<GameObject>();
    private float currentRotationZ = 0f;
    private float currentRotationY = 0f;
    
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        
        // Find trackers if not assigned
        if (landmarkTracker == null)
        {
            landmarkTracker = FindObjectOfType<FacialLandmarkTracker>();
        }
        
        if (faceTracker == null)
        {
            faceTracker = FindObjectOfType<WebcamFaceTracker>();
        }
        
        // Store base positions
        if (leftEye != null) baseLeftEyePos = leftEye.rectTransform.anchoredPosition;
        if (rightEye != null) baseRightEyePos = rightEye.rectTransform.anchoredPosition;
        if (mouth != null) baseMouthPos = mouth.rectTransform.anchoredPosition;
        if (leftEyebrow != null) baseLeftEyebrowPos = leftEyebrow.rectTransform.anchoredPosition;
        if (rightEyebrow != null) baseRightEyebrowPos = rightEyebrow.rectTransform.anchoredPosition;
        if (leftHand != null) baseLeftHandPos = leftHand.rectTransform.anchoredPosition;
        if (rightHand != null) baseRightHandPos = rightHand.rectTransform.anchoredPosition;
        
        // Create landmark point displays
        if (showLandmarkPoints)
        {
            CreateLandmarkPoints();
        }
    }
    
    void Update()
    {
        if (landmarkTracker == null) return;
        
        // Update face position
        UpdateFacePosition();
        
        // Update head rotation
        if (rotateWithHead)
        {
            UpdateHeadRotation();
        }
        
        // Update eye positions and sizes
        UpdateEyes();
        
        // Update mouth
        UpdateMouth();
        
        // Update eyebrows
        UpdateEyebrows();
        
        // Update nose
        if (showNose && nose != null)
        {
            UpdateNose();
        }
        
        // Update landmark point displays
        if (showLandmarkPoints)
        {
            UpdateLandmarkPoints();
        }
    }
    
    void UpdateHeadRotation()
    {
        if (landmarkTracker == null || rectTransform == null) return;
        
        // Get rotation from landmark tracker
        float targetRotationZ = landmarkTracker.GetHeadRotationZ();
        float targetRotationY = landmarkTracker.GetHeadRotationY();
        
        // Clamp rotations
        targetRotationZ = Mathf.Clamp(targetRotationZ, -maxRotationZ, maxRotationZ);
        targetRotationY = Mathf.Clamp(targetRotationY, -maxRotationY, maxRotationY);
        
        // Smooth rotation
        currentRotationZ = Mathf.Lerp(currentRotationZ, targetRotationZ, Time.deltaTime * rotationSmoothing);
        currentRotationY = Mathf.Lerp(currentRotationY, targetRotationY, Time.deltaTime * rotationSmoothing);
        
        // Apply rotation to smiley face
        // Z rotation (tilt) is the main visual rotation
        // Y rotation (yaw) can be used for slight perspective effect
        rectTransform.localRotation = Quaternion.Euler(0, 0, currentRotationZ);
        
        // Optional: Apply slight scale based on yaw for 3D effect
        if (Mathf.Abs(currentRotationY) > 0.1f)
        {
            float scaleFactor = 1f - (Mathf.Abs(currentRotationY) / maxRotationY) * 0.2f;
            rectTransform.localScale = Vector3.one * scaleFactor;
        }
        else
        {
            rectTransform.localScale = Vector3.one;
        }
    }
    
    void UpdateFacePosition()
    {
        if (faceTracker == null || rectTransform == null) return;
        
        Vector2 facePos = faceTracker.GetFacePosition();
        Vector2 targetPos = new Vector2(
            (facePos.x - 0.5f) * Screen.width,
            (0.5f - facePos.y) * Screen.height
        );
        
        rectTransform.anchoredPosition = Vector2.Lerp(
            rectTransform.anchoredPosition,
            targetPos,
            Time.deltaTime * followSpeed
        );
    }
    
    void UpdateEyes()
    {
        if (landmarkTracker == null) return;
        
        Vector2 leftEyePos = landmarkTracker.GetLeftEye();
        Vector2 rightEyePos = landmarkTracker.GetRightEye();
        Vector2 faceCenter = faceTracker != null ? faceTracker.GetFacePosition() : new Vector2(0.5f, 0.5f);
        
        // Calculate eye positions relative to face center
        Vector2 leftEyeOffset = (leftEyePos - faceCenter) * 200f; // Scale factor
        Vector2 rightEyeOffset = (rightEyePos - faceCenter) * 200f;
        
        // Update left eye position
        if (leftEye != null)
        {
            leftEye.rectTransform.anchoredPosition = baseLeftEyePos + leftEyeOffset;
            
            // Calculate eye size based on distance from face center (blinking detection)
            float leftEyeDistance = Vector2.Distance(leftEyePos, faceCenter);
            float leftEyeScale = Mathf.Lerp(eyeScaleMin, eyeScaleMax, leftEyeDistance * 5f);
            leftEye.rectTransform.localScale = Vector3.one * Mathf.Clamp(leftEyeScale, eyeScaleMin, eyeScaleMax);
        }
        
        // Update right eye position
        if (rightEye != null)
        {
            rightEye.rectTransform.anchoredPosition = baseRightEyePos + rightEyeOffset;
            
            float rightEyeDistance = Vector2.Distance(rightEyePos, faceCenter);
            float rightEyeScale = Mathf.Lerp(eyeScaleMin, eyeScaleMax, rightEyeDistance * 5f);
            rightEye.rectTransform.localScale = Vector3.one * Mathf.Clamp(rightEyeScale, eyeScaleMin, eyeScaleMax);
        }
    }
    
    void UpdateMouth()
    {
        if (landmarkTracker == null || mouth == null) return;
        
        Vector2 mouthPos = landmarkTracker.GetMouth();
        Vector2 faceCenter = faceTracker != null ? faceTracker.GetFacePosition() : new Vector2(0.5f, 0.5f);
        
        // Calculate mouth position relative to face center
        Vector2 mouthOffset = (mouthPos - faceCenter) * 200f;
        mouth.rectTransform.anchoredPosition = baseMouthPos + mouthOffset;
        
        // Calculate mouth size based on distance (mouth open detection)
        float mouthDistance = Vector2.Distance(mouthPos, faceCenter);
        float mouthScale = Mathf.Lerp(0.5f, mouthOpenMax, mouthDistance * 3f);
        
        Vector2 mouthSize = new Vector2(60f, 15f) * mouthScale;
        mouth.rectTransform.sizeDelta = mouthSize;
    }
    
    void UpdateEyebrows()
    {
        if (landmarkTracker == null) return;
        
        Vector2 leftEyebrowPos = landmarkTracker.GetLeftEyebrow();
        Vector2 rightEyebrowPos = landmarkTracker.GetRightEyebrow();
        Vector2 faceCenter = faceTracker != null ? faceTracker.GetFacePosition() : new Vector2(0.5f, 0.5f);
        
        // Update eyebrow positions
        if (leftEyebrow != null)
        {
            Vector2 leftEyebrowOffset = (leftEyebrowPos - faceCenter) * 200f;
            leftEyebrow.rectTransform.anchoredPosition = baseLeftEyebrowPos + leftEyebrowOffset;
        }
        
        if (rightEyebrow != null)
        {
            Vector2 rightEyebrowOffset = (rightEyebrowPos - faceCenter) * 200f;
            rightEyebrow.rectTransform.anchoredPosition = baseRightEyebrowPos + rightEyebrowOffset;
        }
    }
    
    void UpdateNose()
    {
        if (landmarkTracker == null || nose == null) return;
        
        Vector2 nosePos = landmarkTracker.GetLandmark("Nose");
        Vector2 faceCenter = faceTracker != null ? faceTracker.GetFacePosition() : new Vector2(0.5f, 0.5f);
        
        Vector2 noseOffset = (nosePos - faceCenter) * 200f;
        nose.rectTransform.anchoredPosition = noseOffset;
    }
    
    void CreateLandmarkPoints()
    {
        string[] landmarks = { "LeftEye", "RightEye", "Nose", "Mouth", "LeftEyebrow", "RightEyebrow" };
        
        foreach (string landmark in landmarks)
        {
            GameObject point = new GameObject($"LandmarkPoint_{landmark}");
            point.transform.SetParent(transform, false);
            
            RectTransform rect = point.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(10, 10);
            rect.anchoredPosition = Vector2.zero;
            
            Image img = point.AddComponent<Image>();
            img.color = Color.green;
            
            // Create circle texture
            Texture2D tex = CreateCircleTexture(10, 10, Color.green);
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 10, 10), new Vector2(0.5f, 0.5f));
            img.sprite = sprite;
            
            landmarkPoints.Add(point);
        }
    }
    
    void UpdateLandmarkPoints()
    {
        if (landmarkTracker == null || landmarkPoints.Count == 0) return;
        
        string[] landmarks = { "LeftEye", "RightEye", "Nose", "Mouth", "LeftEyebrow", "RightEyebrow" };
        Vector2 faceCenter = faceTracker != null ? faceTracker.GetFacePosition() : new Vector2(0.5f, 0.5f);
        
        for (int i = 0; i < landmarks.Length && i < landmarkPoints.Count; i++)
        {
            Vector2 landmarkPos = landmarkTracker.GetLandmark(landmarks[i]);
            Vector2 offset = (landmarkPos - faceCenter) * 200f;
            
            if (landmarkPoints[i] != null)
            {
                landmarkPoints[i].GetComponent<RectTransform>().anchoredPosition = offset;
            }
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
    
    // ============================================
    // EXTERNAL LANDMARK INPUT (for HTML5 Face Pipe)
    // ============================================
    
    private bool useExternalLandmarks = false;
    private Vector2 extLeftEye, extRightEye, extNose, extMouth;
    private Vector2 extLeftEyebrow, extRightEyebrow;
    private Vector2 extLeftHand, extRightHand;
    private bool hasLeftHand, hasRightHand;
    private float extRotationZ, extRotationY;
    
    /// <summary>
    /// Update face and hands from external landmark source (e.g., HTML5/MediaPipe via WebSocket).
    /// </summary>
    public void UpdateFromExternalLandmarks(
        Vector2 leftEyePos, Vector2 rightEyePos, 
        Vector2 nosePos, Vector2 mouthPos,
        Vector2 leftEyebrowPos, Vector2 rightEyebrowPos,
        float rotationZ, float rotationY,
        Vector2? leftHandPos = null, Vector2? rightHandPos = null)
    {
        useExternalLandmarks = true;
        extLeftEye = leftEyePos;
        extRightEye = rightEyePos;
        extNose = nosePos;
        extMouth = mouthPos;
        extLeftEyebrow = leftEyebrowPos;
        extRightEyebrow = rightEyebrowPos;
        extRotationZ = rotationZ;
        extRotationY = rotationY;
        
        hasLeftHand = leftHandPos.HasValue;
        if (hasLeftHand) extLeftHand = leftHandPos.Value;
        
        hasRightHand = rightHandPos.HasValue;
        if (hasRightHand) extRightHand = rightHandPos.Value;
        
        // Directly apply external landmarks
        ApplyExternalLandmarks();
    }
    
    void ApplyExternalLandmarks()
    {
        if (rectTransform == null) return;
        
        // Apply rotation
        if (rotateWithHead)
        {
            float targetZ = Mathf.Clamp(extRotationZ, -maxRotationZ, maxRotationZ);
            float targetY = Mathf.Clamp(extRotationY, -maxRotationY, maxRotationY);
            
            currentRotationZ = Mathf.Lerp(currentRotationZ, targetZ, Time.deltaTime * rotationSmoothing);
            currentRotationY = Mathf.Lerp(currentRotationY, targetY, Time.deltaTime * rotationSmoothing);
            
            rectTransform.localRotation = Quaternion.Euler(0, 0, currentRotationZ);
            
            // 3D perspective effect based on yaw
            if (Mathf.Abs(currentRotationY) > 0.1f)
            {
                float scaleFactor = 1f - (Mathf.Abs(currentRotationY) / maxRotationY) * 0.2f;
                rectTransform.localScale = Vector3.one * scaleFactor;
            }
            else
            {
                rectTransform.localScale = Vector3.one;
            }
        }
        
        // Calculate face center from external landmarks
        Vector2 faceCenter = (extLeftEye + extRightEye + extNose + extMouth) / 4f;
        
        // Update eyes
        if (leftEye != null)
        {
            Vector2 offset = (extLeftEye - faceCenter) * 200f;
            leftEye.rectTransform.anchoredPosition = baseLeftEyePos + offset;
        }
        
        if (rightEye != null)
        {
            Vector2 offset = (extRightEye - faceCenter) * 200f;
            rightEye.rectTransform.anchoredPosition = baseRightEyePos + offset;
        }
        
        // Update mouth
        if (mouth != null)
        {
            Vector2 offset = (extMouth - faceCenter) * 200f;
            mouth.rectTransform.anchoredPosition = baseMouthPos + offset;
        }
        
        // Update eyebrows
        if (leftEyebrow != null)
        {
            Vector2 offset = (extLeftEyebrow - faceCenter) * 200f;
            leftEyebrow.rectTransform.anchoredPosition = baseLeftEyebrowPos + offset;
        }
        
        if (rightEyebrow != null)
        {
            Vector2 offset = (extRightEyebrow - faceCenter) * 200f;
            rightEyebrow.rectTransform.anchoredPosition = baseRightEyebrowPos + offset;
        }
        
        // Update nose
        if (showNose && nose != null)
        {
            Vector2 offset = (extNose - faceCenter) * 200f;
            nose.rectTransform.anchoredPosition = offset;
        }
        
        // Update hands
        if (leftHand != null)
        {
            leftHand.gameObject.SetActive(hasLeftHand);
            if (hasLeftHand)
            {
                Vector2 offset = (extLeftHand - faceCenter) * 300f; // Larger range for hands
                leftHand.rectTransform.anchoredPosition = Vector2.Lerp(
                    leftHand.rectTransform.anchoredPosition,
                    baseLeftHandPos + offset,
                    Time.deltaTime * followSpeed
                );
            }
        }
        
        if (rightHand != null)
        {
            rightHand.gameObject.SetActive(hasRightHand);
            if (hasRightHand)
            {
                Vector2 offset = (extRightHand - faceCenter) * 300f;
                rightHand.rectTransform.anchoredPosition = Vector2.Lerp(
                    rightHand.rectTransform.anchoredPosition,
                    baseRightHandPos + offset,
                    Time.deltaTime * followSpeed
                );
            }
        }
    }
    
    /// <summary>
    /// Check if using external landmarks (HTML5 pipe)
    /// </summary>
    public bool IsUsingExternalLandmarks => useExternalLandmarks;
    
    /// <summary>
    /// Switch back to internal landmark tracker
    /// </summary>
    public void UseInternalTracker()
    {
        useExternalLandmarks = false;
    }
}

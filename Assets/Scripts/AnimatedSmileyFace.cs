using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Animated smiley face that tracks webcam face position
/// </summary>
public class AnimatedSmileyFace : MonoBehaviour
{
    [Header("Tracking Settings")]
    public WebcamFaceTracker faceTracker;
    [SerializeField] private bool followFacePosition = true;
    [SerializeField] private float followSpeed = 5f;
    [SerializeField] private Vector2 positionOffset = Vector2.zero;
    
    [Header("Animation Settings")]
    [SerializeField] private float blinkInterval = 3f;
    [SerializeField] private float blinkDuration = 0.2f;
    [SerializeField] private float smileAnimationSpeed = 2f;
    [SerializeField] private float eyeWiggleAmount = 5f;
    [SerializeField] private float eyeWiggleSpeed = 3f;
    
    [Header("Face Parts")]
    public Image faceCircle;
    public Image leftEye;
    public Image rightEye;
    public Image mouth;
    
    [Header("Colors")]
    [SerializeField] private Color faceColor = Color.yellow;
    [SerializeField] private Color eyeColor = Color.black;
    [SerializeField] private Color mouthColor = Color.black;
    
    private RectTransform rectTransform;
    private float blinkTimer = 0f;
    private bool isBlinking = false;
    private float smileTimer = 0f;
    private float eyeWiggleTimer = 0f;
    private Vector2 baseEyePosition;
    private Vector2 baseMouthPosition;
    
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        
        // Find face tracker if not assigned
        if (faceTracker == null)
        {
            faceTracker = FindObjectOfType<WebcamFaceTracker>();
        }
        
        // Setup face parts if using UI
        SetupFaceParts();
    }
    
    void SetupFaceParts()
    {
        // If no face parts assigned, try to find them or create them
        if (faceCircle == null)
        {
            // Try to find existing face circle
            Image[] images = GetComponentsInChildren<Image>();
            foreach (Image img in images)
            {
                if (img.name.Contains("Face") || img.name.Contains("Circle"))
                {
                    faceCircle = img;
                    break;
                }
            }
        }
        
        // Set colors
        if (faceCircle != null)
        {
            faceCircle.color = faceColor;
        }
        if (leftEye != null)
        {
            leftEye.color = eyeColor;
            baseEyePosition = leftEye.rectTransform.anchoredPosition;
        }
        if (rightEye != null)
        {
            rightEye.color = eyeColor;
        }
        if (mouth != null)
        {
            mouth.color = mouthColor;
            baseMouthPosition = mouth.rectTransform.anchoredPosition;
        }
    }
    
    void Update()
    {
        // Follow face position
        if (followFacePosition && faceTracker != null)
        {
            Vector2 facePos = faceTracker.GetFacePosition();
            Vector2 targetPos = new Vector2(
                (facePos.x - 0.5f) * Screen.width + positionOffset.x,
                (0.5f - facePos.y) * Screen.height + positionOffset.y
            );
            
            if (rectTransform != null)
            {
                rectTransform.anchoredPosition = Vector2.Lerp(
                    rectTransform.anchoredPosition,
                    targetPos,
                    Time.deltaTime * followSpeed
                );
            }
        }
        
        // Update animations
        UpdateBlinkAnimation();
        UpdateSmileAnimation();
        UpdateEyeWiggle();
    }
    
    void UpdateBlinkAnimation()
    {
        blinkTimer += Time.deltaTime;
        
        if (!isBlinking && blinkTimer >= blinkInterval)
        {
            isBlinking = true;
            blinkTimer = 0f;
        }
        
        if (isBlinking)
        {
            float blinkProgress = blinkTimer / blinkDuration;
            
            if (blinkProgress >= 1f)
            {
                isBlinking = false;
                blinkTimer = 0f;
                blinkProgress = 0f;
            }
            
            // Scale eyes vertically to create blink effect
            float eyeScale = Mathf.Abs(Mathf.Sin(blinkProgress * Mathf.PI));
            
            if (leftEye != null)
            {
                leftEye.rectTransform.localScale = new Vector3(1f, eyeScale, 1f);
            }
            if (rightEye != null)
            {
                rightEye.rectTransform.localScale = new Vector3(1f, eyeScale, 1f);
            }
        }
        else
        {
            // Reset eye scale
            if (leftEye != null)
            {
                leftEye.rectTransform.localScale = Vector3.one;
            }
            if (rightEye != null)
            {
                rightEye.rectTransform.localScale = Vector3.one;
            }
        }
    }
    
    void UpdateSmileAnimation()
    {
        smileTimer += Time.deltaTime * smileAnimationSpeed;
        
        if (mouth != null)
        {
            // Animate mouth to create smile effect
            float smileAmount = (Mathf.Sin(smileTimer) + 1f) * 0.5f; // 0 to 1
            float mouthWidth = 40f + smileAmount * 20f;
            float mouthHeight = 10f - smileAmount * 5f;
            
            mouth.rectTransform.sizeDelta = new Vector2(mouthWidth, mouthHeight);
            
            // Adjust mouth position for smile curve
            Vector2 mouthPos = baseMouthPosition;
            mouthPos.y += smileAmount * 5f;
            mouth.rectTransform.anchoredPosition = mouthPos;
        }
    }
    
    void UpdateEyeWiggle()
    {
        eyeWiggleTimer += Time.deltaTime * eyeWiggleSpeed;
        
        if (leftEye != null && rightEye != null)
        {
            float wiggleX = Mathf.Sin(eyeWiggleTimer) * eyeWiggleAmount;
            float wiggleY = Mathf.Cos(eyeWiggleTimer * 0.7f) * eyeWiggleAmount * 0.5f;
            
            leftEye.rectTransform.anchoredPosition = baseEyePosition + new Vector2(
                -20f + wiggleX,
                wiggleY
            );
            
            rightEye.rectTransform.anchoredPosition = baseEyePosition + new Vector2(
                20f - wiggleX,
                wiggleY
            );
        }
    }
    
    /// <summary>
    /// Trigger a manual blink
    /// </summary>
    public void Blink()
    {
        isBlinking = true;
        blinkTimer = 0f;
    }
    
    /// <summary>
    /// Set smile intensity (0-1)
    /// </summary>
    public void SetSmile(float intensity)
    {
        smileTimer = Mathf.Asin(Mathf.Clamp01(intensity) * 2f - 1f) / smileAnimationSpeed;
    }
}

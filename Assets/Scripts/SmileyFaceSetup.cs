using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Setup script to create a complete smiley face tracking system
/// </summary>
public class SmileyFaceSetup : MonoBehaviour
{
    /// <summary>
    /// Public method for CLI access - creates just the enhanced smiley face
    /// </summary>
    [ContextMenu("Create Enhanced Smiley Face (CLI)")]
    public void CreateEnhancedSmileyFace()
    {
        Debug.Log("=== Creating Enhanced Smiley Face (CLI Mode) ===");
        
        // Ensure Canvas exists
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        // Create all components
        CreateWebcamDisplay(canvas);
        CreateFaceTracker(canvas);
        CreateFacialLandmarkTracker();
        CreateLandmarkDisplayOverlay();
        CreateEnhancedSmileyFace(canvas);
        
        Debug.Log("=== Enhanced Smiley Face Created! ===");
    }
    
    [ContextMenu("Setup Smiley Face Tracker")]
    public void SetupSmileyFaceTracker()
    {
        Debug.Log("=== Setting up Enhanced Smiley Face Tracker ===");
        
        // Create Canvas if it doesn't exist
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        // Create webcam display
        CreateWebcamDisplay(canvas);
        
        // Create face tracker
        CreateFaceTracker(canvas);
        
        // Create facial landmark tracker
        CreateFacialLandmarkTracker();
        
        // Create landmark display overlay
        CreateLandmarkDisplayOverlay();
        
        // Create enhanced smiley face
        CreateEnhancedSmileyFace(canvas);
        
        Debug.Log("=== Enhanced Smiley Face Tracker Setup Complete! ===");
        Debug.Log("Make sure to grant webcam permissions when prompted.");
    }
    
    void CreateLandmarkDisplayOverlay()
    {
        // Check if already exists
        if (FindObjectOfType<LandmarkDisplayOverlay>() != null) return;
        
        GameObject overlayObj = new GameObject("LandmarkDisplayOverlay");
        LandmarkDisplayOverlay overlay = overlayObj.AddComponent<LandmarkDisplayOverlay>();
        
        // Find webcam display
        RawImage webcamDisplay = GameObject.Find("WebcamDisplay")?.GetComponent<RawImage>();
        if (webcamDisplay != null)
        {
            overlay.webcamDisplay = webcamDisplay;
        }
        
        // Find landmark tracker
        FacialLandmarkTracker tracker = FindObjectOfType<FacialLandmarkTracker>();
        if (tracker != null)
        {
            overlay.landmarkTracker = tracker;
        }
        
        Debug.Log("✓ Landmark display overlay created");
    }
    
    void CreateFacialLandmarkTracker()
    {
        // Check if already exists
        if (FindObjectOfType<FacialLandmarkTracker>() != null) return;
        
        GameObject trackerObj = new GameObject("FacialLandmarkTracker");
        FacialLandmarkTracker tracker = trackerObj.AddComponent<FacialLandmarkTracker>();
        
        Debug.Log("✓ Facial landmark tracker created");
    }
    
    void CreateWebcamDisplay(Canvas canvas)
    {
        // Check if webcam display already exists
        if (GameObject.Find("WebcamDisplay") != null) return;
        
        GameObject displayObj = new GameObject("WebcamDisplay");
        displayObj.transform.SetParent(canvas.transform, false);
        
        RectTransform rect = displayObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(640, 480);
        rect.anchoredPosition = new Vector2(-320, 0);
        
        RawImage rawImage = displayObj.AddComponent<RawImage>();
        
        // Add face indicator
        GameObject indicatorObj = new GameObject("FaceIndicator");
        indicatorObj.transform.SetParent(displayObj.transform, false);
        
        RectTransform indicatorRect = indicatorObj.AddComponent<RectTransform>();
        indicatorRect.sizeDelta = new Vector2(50, 50);
        indicatorRect.anchoredPosition = Vector2.zero;
        
        Image indicator = indicatorObj.AddComponent<Image>();
        indicator.color = Color.red;
        
        // Create circle sprite for indicator
        Texture2D circleTex = CreateCircleTexture(50, 50, Color.red);
        Sprite circleSprite = Sprite.Create(circleTex, new Rect(0, 0, 50, 50), new Vector2(0.5f, 0.5f));
        indicator.sprite = circleSprite;
        
        Debug.Log("✓ Webcam display created");
    }
    
    void CreateFaceTracker(Canvas canvas)
    {
        // Check if tracker already exists
        WebcamFaceTracker tracker = FindObjectOfType<WebcamFaceTracker>();
        if (tracker != null) return;
        
        GameObject trackerObj = new GameObject("WebcamFaceTracker");
        tracker = trackerObj.AddComponent<WebcamFaceTracker>();
        
        // Find webcam display
        RawImage webcamDisplay = GameObject.Find("WebcamDisplay")?.GetComponent<RawImage>();
        if (webcamDisplay != null)
        {
            tracker.webcamDisplay = webcamDisplay;
        }
        
        // Find face indicator
        RectTransform faceIndicator = GameObject.Find("FaceIndicator")?.GetComponent<RectTransform>();
        if (faceIndicator != null)
        {
            tracker.faceIndicator = faceIndicator;
        }
        
        Debug.Log("✓ Face tracker created");
    }
    
    void CreateAnimatedSmileyFace(Canvas canvas)
    {
        // Check if smiley face already exists
        if (GameObject.Find("AnimatedSmileyFace") != null) return;
        
        GameObject smileyObj = new GameObject("AnimatedSmileyFace");
        smileyObj.transform.SetParent(canvas.transform, false);
        
        RectTransform rect = smileyObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(200, 200);
        rect.anchoredPosition = new Vector2(320, 0);
        
        AnimatedSmileyFace smiley = smileyObj.AddComponent<AnimatedSmileyFace>();
        
        // Create face circle
        GameObject faceCircleObj = new GameObject("FaceCircle");
        faceCircleObj.transform.SetParent(smileyObj.transform, false);
        RectTransform faceRect = faceCircleObj.AddComponent<RectTransform>();
        faceRect.anchorMin = Vector2.zero;
        faceRect.anchorMax = Vector2.one;
        faceRect.sizeDelta = Vector2.zero;
        
        Image faceCircle = faceCircleObj.AddComponent<Image>();
        Texture2D circleTex = CreateCircleTexture(200, 200, Color.yellow);
        Sprite circleSprite = Sprite.Create(circleTex, new Rect(0, 0, 200, 200), new Vector2(0.5f, 0.5f));
        faceCircle.sprite = circleSprite;
        faceCircle.color = Color.yellow;
        
        // Create left eye
        GameObject leftEyeObj = new GameObject("LeftEye");
        leftEyeObj.transform.SetParent(smileyObj.transform, false);
        RectTransform leftEyeRect = leftEyeObj.AddComponent<RectTransform>();
        leftEyeRect.anchorMin = new Vector2(0.5f, 0.5f);
        leftEyeRect.anchorMax = new Vector2(0.5f, 0.5f);
        leftEyeRect.sizeDelta = new Vector2(30, 30);
        leftEyeRect.anchoredPosition = new Vector2(-40, 20);
        
        Image leftEye = leftEyeObj.AddComponent<Image>();
        Texture2D eyeTex = CreateCircleTexture(30, 30, Color.black);
        Sprite eyeSprite = Sprite.Create(eyeTex, new Rect(0, 0, 30, 30), new Vector2(0.5f, 0.5f));
        leftEye.sprite = eyeSprite;
        leftEye.color = Color.black;
        
        // Create right eye
        GameObject rightEyeObj = new GameObject("RightEye");
        rightEyeObj.transform.SetParent(smileyObj.transform, false);
        RectTransform rightEyeRect = rightEyeObj.AddComponent<RectTransform>();
        rightEyeRect.anchorMin = new Vector2(0.5f, 0.5f);
        rightEyeRect.anchorMax = new Vector2(0.5f, 0.5f);
        rightEyeRect.sizeDelta = new Vector2(30, 30);
        rightEyeRect.anchoredPosition = new Vector2(40, 20);
        
        Image rightEye = rightEyeObj.AddComponent<Image>();
        rightEye.sprite = eyeSprite;
        rightEye.color = Color.black;
        
        // Create mouth
        GameObject mouthObj = new GameObject("Mouth");
        mouthObj.transform.SetParent(smileyObj.transform, false);
        RectTransform mouthRect = mouthObj.AddComponent<RectTransform>();
        mouthRect.anchorMin = new Vector2(0.5f, 0.5f);
        mouthRect.anchorMax = new Vector2(0.5f, 0.5f);
        mouthRect.sizeDelta = new Vector2(60, 15);
        mouthRect.anchoredPosition = new Vector2(0, -40);
        
        Image mouth = mouthObj.AddComponent<Image>();
        Texture2D mouthTex = CreateCircleTexture(60, 15, Color.black);
        Sprite mouthSprite = Sprite.Create(mouthTex, new Rect(0, 0, 60, 15), new Vector2(0.5f, 0.5f));
        mouth.sprite = mouthSprite;
        mouth.color = Color.black;
        
        // Assign references
        smiley.faceCircle = faceCircle;
        smiley.leftEye = leftEye;
        smiley.rightEye = rightEye;
        smiley.mouth = mouth;
        
        // Find face tracker
        WebcamFaceTracker tracker = FindObjectOfType<WebcamFaceTracker>();
        if (tracker != null)
        {
            smiley.faceTracker = tracker;
        }
        
        Debug.Log("✓ Animated smiley face created");
    }
    
    void CreateEnhancedSmileyFace(Canvas canvas)
    {
        // Check if enhanced smiley already exists
        if (GameObject.Find("EnhancedSmileyFace") != null) return;
        
        GameObject smileyObj = new GameObject("EnhancedSmileyFace");
        smileyObj.transform.SetParent(canvas.transform, false);
        
        RectTransform rect = smileyObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(200, 200);
        rect.anchoredPosition = new Vector2(320, 0);
        
        EnhancedSmileyFace smiley = smileyObj.AddComponent<EnhancedSmileyFace>();
        
        // Create face circle
        GameObject faceCircleObj = new GameObject("FaceCircle");
        faceCircleObj.transform.SetParent(smileyObj.transform, false);
        RectTransform faceRect = faceCircleObj.AddComponent<RectTransform>();
        faceRect.anchorMin = Vector2.zero;
        faceRect.anchorMax = Vector2.one;
        faceRect.sizeDelta = Vector2.zero;
        
        Image faceCircle = faceCircleObj.AddComponent<Image>();
        Texture2D circleTex = CreateCircleTexture(200, 200, Color.yellow);
        Sprite circleSprite = Sprite.Create(circleTex, new Rect(0, 0, 200, 200), new Vector2(0.5f, 0.5f));
        faceCircle.sprite = circleSprite;
        faceCircle.color = Color.yellow;
        
        // Create left eyebrow
        GameObject leftEyebrowObj = new GameObject("LeftEyebrow");
        leftEyebrowObj.transform.SetParent(smileyObj.transform, false);
        RectTransform leftEyebrowRect = leftEyebrowObj.AddComponent<RectTransform>();
        leftEyebrowRect.anchorMin = new Vector2(0.5f, 0.5f);
        leftEyebrowRect.anchorMax = new Vector2(0.5f, 0.5f);
        leftEyebrowRect.sizeDelta = new Vector2(25, 8);
        leftEyebrowRect.anchoredPosition = new Vector2(-40, 45);
        Image leftEyebrow = leftEyebrowObj.AddComponent<Image>();
        Texture2D eyebrowTex = CreateCircleTexture(25, 8, Color.black);
        Sprite eyebrowSprite = Sprite.Create(eyebrowTex, new Rect(0, 0, 25, 8), new Vector2(0.5f, 0.5f));
        leftEyebrow.sprite = eyebrowSprite;
        leftEyebrow.color = Color.black;
        
        // Create right eyebrow
        GameObject rightEyebrowObj = new GameObject("RightEyebrow");
        rightEyebrowObj.transform.SetParent(smileyObj.transform, false);
        RectTransform rightEyebrowRect = rightEyebrowObj.AddComponent<RectTransform>();
        rightEyebrowRect.anchorMin = new Vector2(0.5f, 0.5f);
        rightEyebrowRect.anchorMax = new Vector2(0.5f, 0.5f);
        rightEyebrowRect.sizeDelta = new Vector2(25, 8);
        rightEyebrowRect.anchoredPosition = new Vector2(40, 45);
        Image rightEyebrow = rightEyebrowObj.AddComponent<Image>();
        rightEyebrow.sprite = eyebrowSprite;
        rightEyebrow.color = Color.black;
        
        // Create left eye
        GameObject leftEyeObj = new GameObject("LeftEye");
        leftEyeObj.transform.SetParent(smileyObj.transform, false);
        RectTransform leftEyeRect = leftEyeObj.AddComponent<RectTransform>();
        leftEyeRect.anchorMin = new Vector2(0.5f, 0.5f);
        leftEyeRect.anchorMax = new Vector2(0.5f, 0.5f);
        leftEyeRect.sizeDelta = new Vector2(30, 30);
        leftEyeRect.anchoredPosition = new Vector2(-40, 20);
        Image leftEye = leftEyeObj.AddComponent<Image>();
        Texture2D eyeTex = CreateCircleTexture(30, 30, Color.black);
        Sprite eyeSprite = Sprite.Create(eyeTex, new Rect(0, 0, 30, 30), new Vector2(0.5f, 0.5f));
        leftEye.sprite = eyeSprite;
        leftEye.color = Color.black;
        
        // Create right eye
        GameObject rightEyeObj = new GameObject("RightEye");
        rightEyeObj.transform.SetParent(smileyObj.transform, false);
        RectTransform rightEyeRect = rightEyeObj.AddComponent<RectTransform>();
        rightEyeRect.anchorMin = new Vector2(0.5f, 0.5f);
        rightEyeRect.anchorMax = new Vector2(0.5f, 0.5f);
        rightEyeRect.sizeDelta = new Vector2(30, 30);
        rightEyeRect.anchoredPosition = new Vector2(40, 20);
        Image rightEye = rightEyeObj.AddComponent<Image>();
        rightEye.sprite = eyeSprite;
        rightEye.color = Color.black;
        
        // Create nose
        GameObject noseObj = new GameObject("Nose");
        noseObj.transform.SetParent(smileyObj.transform, false);
        RectTransform noseRect = noseObj.AddComponent<RectTransform>();
        noseRect.anchorMin = new Vector2(0.5f, 0.5f);
        noseRect.anchorMax = new Vector2(0.5f, 0.5f);
        noseRect.sizeDelta = new Vector2(15, 20);
        noseRect.anchoredPosition = new Vector2(0, -5);
        Image nose = noseObj.AddComponent<Image>();
        Texture2D noseTex = CreateCircleTexture(15, 20, Color.black);
        Sprite noseSprite = Sprite.Create(noseTex, new Rect(0, 0, 15, 20), new Vector2(0.5f, 0.5f));
        nose.sprite = noseSprite;
        nose.color = new Color(0.3f, 0.3f, 0.3f);
        
        // Create mouth
        GameObject mouthObj = new GameObject("Mouth");
        mouthObj.transform.SetParent(smileyObj.transform, false);
        RectTransform mouthRect = mouthObj.AddComponent<RectTransform>();
        mouthRect.anchorMin = new Vector2(0.5f, 0.5f);
        mouthRect.anchorMax = new Vector2(0.5f, 0.5f);
        mouthRect.sizeDelta = new Vector2(60, 15);
        mouthRect.anchoredPosition = new Vector2(0, -40);
        Image mouth = mouthObj.AddComponent<Image>();
        Texture2D mouthTex = CreateCircleTexture(60, 15, Color.black);
        Sprite mouthSprite = Sprite.Create(mouthTex, new Rect(0, 0, 60, 15), new Vector2(0.5f, 0.5f));
        mouth.sprite = mouthSprite;
        mouth.color = Color.black;
        
        // Assign references
        smiley.faceCircle = faceCircle;
        smiley.leftEyebrow = leftEyebrow;
        smiley.rightEyebrow = rightEyebrow;
        smiley.leftEye = leftEye;
        smiley.rightEye = rightEye;
        smiley.nose = nose;
        smiley.mouth = mouth;
        
        // Create left hand
        GameObject leftHandObj = new GameObject("LeftHand");
        leftHandObj.transform.SetParent(smileyObj.transform, false);
        RectTransform leftHandRect = leftHandObj.AddComponent<RectTransform>();
        leftHandRect.sizeDelta = new Vector2(40, 40);
        leftHandRect.anchoredPosition = new Vector2(-150, -50);
        Image leftHand = leftHandObj.AddComponent<Image>();
        Texture2D handTex = CreateCircleTexture(40, 40, new Color(1f, 0.8f, 0.2f)); // Slightly different yellow
        leftHand.sprite = Sprite.Create(handTex, new Rect(0, 0, 40, 40), new Vector2(0.5f, 0.5f));
        smiley.leftHand = leftHand;
        leftHandObj.SetActive(false); // Hide by default until tracked
        
        // Create right hand
        GameObject rightHandObj = new GameObject("RightHand");
        rightHandObj.transform.SetParent(smileyObj.transform, false);
        RectTransform rightHandRect = rightHandObj.AddComponent<RectTransform>();
        rightHandRect.sizeDelta = new Vector2(40, 40);
        rightHandRect.anchoredPosition = new Vector2(150, -50);
        Image rightHand = rightHandObj.AddComponent<Image>();
        rightHand.sprite = leftHand.sprite;
        smiley.rightHand = rightHand;
        rightHandObj.SetActive(false);
        
        // Find trackers
        FacialLandmarkTracker landmarkTracker = FindObjectOfType<FacialLandmarkTracker>();
        if (landmarkTracker != null)
        {
            smiley.landmarkTracker = landmarkTracker;
        }
        
        WebcamFaceTracker faceTracker = FindObjectOfType<WebcamFaceTracker>();
        if (faceTracker != null)
        {
            smiley.faceTracker = faceTracker;
        }
        
        Debug.Log("✓ Enhanced smiley face created with landmarks");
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
}

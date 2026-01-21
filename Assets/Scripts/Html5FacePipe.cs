using UnityEngine;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// WebSocket client that receives face landmark data from an HTML5/MediaPipe face tracker.
/// Bridges browser-based face tracking to Unity.
/// 
/// Setup:
/// 1. Run the HTML5 face tracker page (see html5-face-tracker/index.html)
/// 2. The page will send landmarks via WebSocket to ws://localhost:8081
/// 3. This script receives and applies them to the EnhancedSmileyFace
/// </summary>
public class Html5FacePipe : MonoBehaviour
{
    [Header("Connection")]
    [SerializeField] private string serverUrl = "ws://127.0.0.1:8081";
    [SerializeField] private bool autoReconnect = true;
    [SerializeField] private float reconnectDelay = 2f;
    
    [Header("Target")]
    public EnhancedSmileyFace smiley;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugInfo = true;
    
    // Landmark data (thread-safe)
    private Vector2 leftEye = new Vector2(0.35f, 0.35f);
    private Vector2 rightEye = new Vector2(0.65f, 0.35f);
    private Vector2 nose = new Vector2(0.5f, 0.5f);
    private Vector2 mouth = new Vector2(0.5f, 0.65f);
    private Vector2 leftEyebrow = new Vector2(0.35f, 0.28f);
    private Vector2 rightEyebrow = new Vector2(0.65f, 0.28f);
    private float headRotationZ = 0f;
    private float headRotationY = 0f;
    private Vector2? leftHandPos = null;
    private Vector2? rightHandPos = null;
    private bool hasData = false;
    
    // Connection state
    private ClientWebSocket webSocket;
    private CancellationTokenSource cts;
    private bool isConnected = false;
    private string connectionStatus = "Disconnected";
    private readonly object dataLock = new object();
    
    void Start()
    {
        if (smiley == null)
        {
            smiley = FindObjectOfType<EnhancedSmileyFace>();
        }
        
        ConnectAsync();
    }
    
    async void ConnectAsync()
    {
        cts = new CancellationTokenSource();
        
        while (!cts.Token.IsCancellationRequested)
        {
            try
            {
                connectionStatus = "Connecting...";
                webSocket = new ClientWebSocket();
                
                await webSocket.ConnectAsync(new Uri(serverUrl), cts.Token);
                
                isConnected = true;
                connectionStatus = "Connected";
                Debug.Log($"[Html5FacePipe] Connected to {serverUrl}");
                
                // Receive loop
                await ReceiveLoop();
            }
            catch (Exception ex)
            {
                isConnected = false;
                connectionStatus = $"Error: {ex.Message}";
                Debug.LogWarning($"[Html5FacePipe] Connection failed: {ex.Message}");
            }
            
            // Cleanup
            if (webSocket != null)
            {
                webSocket.Dispose();
                webSocket = null;
            }
            
            isConnected = false;
            
            if (autoReconnect && !cts.Token.IsCancellationRequested)
            {
                connectionStatus = $"Reconnecting in {reconnectDelay}s...";
                await Task.Delay((int)(reconnectDelay * 1000), cts.Token);
            }
            else
            {
                break;
            }
        }
    }
    
    async Task ReceiveLoop()
    {
        var buffer = new byte[4096];
        var messageBuilder = new StringBuilder();
        
        while (webSocket.State == WebSocketState.Open && !cts.Token.IsCancellationRequested)
        {
            try
            {
                var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), cts.Token);
                
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "", cts.Token);
                    break;
                }
                
                messageBuilder.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));
                
                if (result.EndOfMessage)
                {
                    string json = messageBuilder.ToString();
                    messageBuilder.Clear();
                    
                    ParseLandmarkData(json);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Html5FacePipe] Receive error: {ex.Message}");
                break;
            }
        }
    }
    
    void ParseLandmarkData(string json)
    {
        try
        {
            var payload = JsonUtility.FromJson<RootPayload>(json);
            if (payload == null) return;

            lock (dataLock)
            {
                // Parse Face
                if (payload.face != null)
                {
                    var f = payload.face;
                    if (f.leftEye != null) leftEye = new Vector2(f.leftEye.x, f.leftEye.y);
                    if (f.rightEye != null) rightEye = new Vector2(f.rightEye.x, f.rightEye.y);
                    if (f.nose != null) nose = new Vector2(f.nose.x, f.nose.y);
                    if (f.mouth != null) mouth = new Vector2(f.mouth.x, f.mouth.y);
                    if (f.leftEyebrow != null) leftEyebrow = new Vector2(f.leftEyebrow.x, f.leftEyebrow.y);
                    if (f.rightEyebrow != null) rightEyebrow = new Vector2(f.rightEyebrow.x, f.rightEyebrow.y);
                    
                    headRotationZ = f.rotationZ;
                    headRotationY = f.rotationY;
                    hasData = true;
                }

                // Parse Hands
                leftHandPos = null;
                rightHandPos = null;
                if (payload.hands != null)
                {
                    foreach (var hand in payload.hands)
                    {
                        if (hand.landmarks != null && hand.landmarks.Length > 0)
                        {
                            // Use index 0 (wrist) or 9 (middle finger MCP) for position? 
                            // Wrist (0) is a good anchor for "floating hands"
                            var wrist = hand.landmarks[0];
                            if (hand.label == "Left")
                                leftHandPos = new Vector2(wrist.x, wrist.y);
                            else if (hand.label == "Right")
                                rightHandPos = new Vector2(wrist.x, wrist.y);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[Html5FacePipe] Parse error: {ex.Message}");
        }
    }
    
    void Update()
    {
        if (!hasData || smiley == null) return;
        
        lock (dataLock)
        {
            // Feed landmarks to the smiley face
            smiley.UpdateFromExternalLandmarks(
                leftEye, rightEye, nose, mouth,
                leftEyebrow, rightEyebrow,
                headRotationZ, headRotationY,
                leftHandPos, rightHandPos
            );
        }
    }
    
    void OnGUI()
    {
        if (!showDebugInfo) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 300, 150));
        GUILayout.BeginVertical("box");
        
        GUILayout.Label("HTML5 Face Pipe");
        GUILayout.Label($"Status: {connectionStatus}");
        GUILayout.Label($"Has Data: {hasData}");
        
        if (hasData)
        {
            lock (dataLock)
            {
                GUILayout.Label($"Rotation Z: {headRotationZ:F1}°");
                GUILayout.Label($"Rotation Y: {headRotationY:F1}°");
            }
        }
        
        GUILayout.EndVertical();
        GUILayout.EndArea();
    }
    
    void OnDestroy()
    {
        cts?.Cancel();
        
        if (webSocket != null)
        {
            try
            {
                if (webSocket.State == WebSocketState.Open)
                {
                    webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None).Wait(1000);
                }
            }
            catch { }
            
            webSocket.Dispose();
        }
    }
    
    // ============================================
    // Public API
    // ============================================
    
    public bool IsConnected => isConnected;
    public bool HasData => hasData;
    
    public Vector2 GetLeftEye() { lock (dataLock) return leftEye; }
    public Vector2 GetRightEye() { lock (dataLock) return rightEye; }
    public Vector2 GetNose() { lock (dataLock) return nose; }
    public Vector2 GetMouth() { lock (dataLock) return mouth; }
    public float GetHeadRotationZ() { lock (dataLock) return headRotationZ; }
    public float GetHeadRotationY() { lock (dataLock) return headRotationY; }
    
    // ============================================
    // JSON Data Classes
    // ============================================
    
    [Serializable]
    private class RootPayload
    {
        public FacePayload face;
        public HandData[] hands;
    }

    [Serializable]
    private class FacePayload
    {
        public Point leftEye;
        public Point rightEye;
        public Point nose;
        public Point mouth;
        public Point leftEyebrow;
        public Point rightEyebrow;
        public float rotationZ;
        public float rotationY;
    }

    [Serializable]
    private class HandData
    {
        public string label;
        public Point[] landmarks;
    }
    
    [Serializable]
    private class Point
    {
        public float x;
        public float y;
        public float z;
    }
}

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
    [SerializeField] private string serverUrl = "ws://localhost:8081";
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
            // Simple JSON parsing (avoiding external dependencies)
            // Expected format: {"leftEye":{"x":0.35,"y":0.35},"rightEye":{"x":0.65,"y":0.35},...}
            
            var data = JsonUtility.FromJson<LandmarkPayload>(json);
            
            if (data != null)
            {
                lock (dataLock)
                {
                    if (data.leftEye != null)
                        leftEye = new Vector2(data.leftEye.x, data.leftEye.y);
                    if (data.rightEye != null)
                        rightEye = new Vector2(data.rightEye.x, data.rightEye.y);
                    if (data.nose != null)
                        nose = new Vector2(data.nose.x, data.nose.y);
                    if (data.mouth != null)
                        mouth = new Vector2(data.mouth.x, data.mouth.y);
                    if (data.leftEyebrow != null)
                        leftEyebrow = new Vector2(data.leftEyebrow.x, data.leftEyebrow.y);
                    if (data.rightEyebrow != null)
                        rightEyebrow = new Vector2(data.rightEyebrow.x, data.rightEyebrow.y);
                    
                    headRotationZ = data.rotationZ;
                    headRotationY = data.rotationY;
                    hasData = true;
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
                headRotationZ, headRotationY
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
    private class LandmarkPayload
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
    private class Point
    {
        public float x;
        public float y;
        public float z;
    }
}

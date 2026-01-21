# Unity AI Vision & Smiley Face Demo

Interactive 3D character with AI vision and webcam-based face tracking in Unity.

## Features

- **3D Character Controller**: Full movement system with walking, running, and jumping
- **AI Vision System**: Camera-based object detection using field of view and raycasting
- **Interactive Objects**: System for objects that respond to character interactions
- **Webcam Face Tracking**: Real-time face detection and landmark tracking
- **Animated Smiley Face**: Smiley face that mirrors your facial movements
- **HTML5 Face Tracking**: Browser-based MediaPipe integration for accurate tracking
- **CLI Tools**: Command-line interface for batch operations

---

## Quick Start (CLI)

### Option 1: PowerShell CLI (Recommended)

```powershell
# Navigate to project
cd C:\GIT\Unity

# Setup the demo scene
.\cli\unity-cli.ps1 setup-demo

# Or setup the HTML5 face tracking scene
.\cli\unity-cli.ps1 setup-html5

# Start the face tracking server
.\cli\unity-cli.ps1 start-tracker
```

### Option 2: Direct Unity CLI

```powershell
# Setup demo scene
& "C:\Program Files\Unity\Hub\Editor\6000.3.4f1\Editor\Unity.exe" `
  -batchmode -quit `
  -projectPath "C:\GIT\Unity" `
  -executeMethod UnityCliTools.SetupDemoScene
```

### Available CLI Commands

| Command | Description |
|---------|-------------|
| `setup-demo` | Create the AI Vision demo scene |
| `setup-smiley` | Create the smiley face tracking scene |
| `setup-html5` | Create the HTML5 face tracking scene |
| `build` | Build the project for Windows |
| `test` | Run EditMode tests |
| `start-tracker` | Start the HTML5 face tracker server |
| `help` | Show help |

---

## HTML5 Face Tracking Setup

For accurate face tracking using MediaPipe in the browser:

### 1. Install Node.js dependencies

```powershell
cd html5-face-tracker
npm install
```

### 2. Start the server

```powershell
npm start
# Or use CLI:
.\cli\unity-cli.ps1 start-tracker
```

### 3. Open the tracker

Open http://localhost:3000 in your browser

### 4. Run Unity

1. Open Unity and load the `Html5FaceTrackingDemo` scene
2. Press Play
3. In the browser, click "Start Tracking" then "Connect to Unity"

Your smiley face in Unity will now mirror your facial movements!

---

## Project Structure

```
Assets/
â”œâ”€â”€ Scripts/
â”‚   â”œâ”€â”€ CharacterController3D.cs      # Main character movement controller
â”‚   â”œâ”€â”€ AIVisionSystem.cs             # AI vision and object detection
â”‚   â”œâ”€â”€ IInteractable.cs              # Interface for interactable objects
â”‚   â”œâ”€â”€ InteractableObject.cs         # Example interactable object
â”‚   â”œâ”€â”€ AIVisionUI.cs                 # UI for displaying vision information
â”‚   â”œâ”€â”€ SimpleCharacterAnimator.cs    # Basic character animations
â”‚   â””â”€â”€ SceneSetup.cs                 # Automatic scene setup helper
```

## Setup Instructions

### 1. Open in Unity

1. Open Unity Hub
2. Create a new 3D project or open this project folder
3. Wait for Unity to import assets

### 2. Set Up the Scene

#### Option A: Automatic Setup (Recommended)

1. Create an empty GameObject in your scene
2. Add the `SceneSetup` component to it
3. Right-click the component and select "Setup Scene"
4. This will automatically create:
   - Ground plane
   - AI Character with all components
   - Several interactable objects
   - Lighting setup

#### Option B: Manual Setup

1. **Create Ground**:
   - Create a Plane (GameObject > 3D Object > Plane)
   - Scale it to 10x10
   - Position at (0, 0, 0)

2. **Create Character**:
   - Create an empty GameObject named "AICharacter"
   - Add `CharacterController` component
   - Add `CharacterController3D` script
   - Add `AIVisionSystem` script
   - Create a Capsule as child for visual representation
   - Position at (0, 1, 0)

3. **Create Interactable Objects**:
   - Create Cube objects
   - Tag them as "Interactable"
   - Add `InteractableObject` component
   - Position them around the scene

### 3. Configure AI Vision System

1. Select the AICharacter GameObject
2. In the `AIVisionSystem` component:
   - **Detection Range**: How far the character can see (default: 10 units)
   - **Field of View**: Vision cone angle (default: 60 degrees)
   - **Detectable Layers**: Which layers to detect objects on
   - **Target Tags**: Tags to look for (default: "Interactable", "Player", "Enemy")

### 4. Set Up Tags and Layers

1. Go to Edit > Project Settings > Tags and Layers
2. Ensure you have these tags:
   - `Interactable` (for objects the character can interact with)
   - `Player` (optional, for other players)
   - `Enemy` (optional, for enemies)

## Usage

### Controls

- **WASD / Arrow Keys**: Move character
- **Space**: Jump
- **Space (while character selected)**: Trigger manual detection

### How It Works

1. **AI Vision Detection**:
   - The character continuously scans the environment
   - Uses a camera-based vision system with field of view
   - Detects objects within range and in the vision cone
   - Checks line of sight using raycasting

2. **Object Interaction**:
   - When an object is detected, the character moves towards it
   - When close enough (within 2 units), the character stops and interacts
   - Interactable objects respond with visual feedback (color change, rotation)

3. **Visual Feedback**:
   - Debug lines show detection rays (visible in Scene view)
   - Gizmos show the vision cone (visible when character is selected)

## Customization

### Adding New Interactable Objects

1. Create a GameObject (Cube, Sphere, etc.)
2. Tag it as "Interactable"
3. Add the `InteractableObject` component
4. Customize the interaction message and effects

### Creating Custom Interactables

1. Create a script that implements `IInteractable`:
```csharp
public class MyCustomInteractable : MonoBehaviour, IInteractable
{
    public void OnInteract(GameObject interactor)
    {
        // Your custom interaction logic
        Debug.Log("Custom interaction!");
    }
}
```

2. Add the script to your GameObject
3. Tag the GameObject appropriately

### Adjusting Character Behavior

Edit `CharacterController3D.cs`:
- `moveSpeed`: How fast the character moves
- `rotationSpeed`: How fast the character rotates
- `jumpHeight`: Jump height
- `gravity`: Gravity strength

### Adjusting Vision System

Edit `AIVisionSystem.cs`:
- `detectionRange`: Maximum detection distance
- `fieldOfView`: Vision cone angle
- `textureWidth/Height`: Vision camera resolution
- `targetTags`: Which tags to detect

## Advanced Features

### UI Display

To add a UI display for vision information:

1. Create a Canvas (GameObject > UI > Canvas)
2. Add UI elements (Text, RawImage, etc.)
3. Add the `AIVisionUI` component to a GameObject
4. Assign the UI references in the inspector

### Integration with ML-Agents

This system can be extended to work with Unity ML-Agents:
- Use the vision camera feed as observations
- Use detected objects as state information
- Train agents to navigate and interact

### WebCam Integration

To use a real webcam for vision input:

1. Modify `AIVisionSystem.cs` to use `WebCamTexture`
2. Process the webcam feed for object detection
3. Use computer vision libraries (OpenCV for Unity) for advanced detection

## Troubleshooting

### Character Not Moving
- Check that `CharacterController` component is added
- Verify ground has a collider
- Check that ground is on the correct layer

### Objects Not Detected
- Ensure objects have the correct tag ("Interactable")
- Check that objects are within the detection range
- Verify objects are in the field of view
- Check that objects are on detectable layers

### Vision System Not Working
- Verify `AIVisionSystem` component is on the character
- Check that the vision camera is created (should be automatic)
- Look for errors in the Console

## Requirements

- Unity 2020.3 or later (tested on Unity 2021.3 LTS)
- No additional packages required (uses built-in Unity features)

## Future Enhancements

- [ ] Machine learning integration for object recognition
- [ ] Advanced pathfinding to navigate around obstacles
- [ ] Multiple character types with different behaviors
- [ ] Voice commands for character control
- [ ] Gesture recognition
- [ ] Emotion system based on detected objects

## License

This project is provided as-is for educational and development purposes.

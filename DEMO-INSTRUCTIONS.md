# AI Vision Character Demo - Launch Instructions

## Quick Launch

### Method 1: Automatic Setup (Recommended)

1. **Open Unity** and open this project
2. **Create a new scene** or use an existing one:
   - File > New Scene > Basic (Built-in)
   - Save the scene (Ctrl+S) as "AIVisionDemo"
3. **Add Demo Launcher**:
   - Right-click in Hierarchy > Create Empty
   - Name it "DemoLauncher"
   - Add Component > Search for "Demo Launcher"
   - The demo will auto-setup when you press Play
4. **Press Play (▶️)** to launch the demo!

### Method 2: Manual Setup

1. **Create a new scene**
2. **Add Demo Launcher component** to an empty GameObject
3. **Right-click the DemoLauncher component** > "Setup Demo Scene"
4. **Press Play**

## What You'll See

- **AI Character**: Blue capsule with a head that has AI vision
- **8 Colorful Objects**: Arranged in a circle, glowing with lights
- **Ground Plane**: Green ground for the character to walk on
- **UI Instructions**: On-screen controls and information
- **Camera**: Follows the character, can be rotated with right-click

## Demo Features

### Automatic Behavior
- Character continuously scans for objects using AI vision
- Automatically moves towards detected objects
- Stops and interacts when close enough
- Facial expressions change based on state:
  - **Surprised** when detecting objects
  - **Smile** when interacting
  - **Neutral** when idle/walking

### Manual Controls
- **WASD / Arrow Keys**: Move character manually
- **Space**: Jump
- **Right Mouse + Drag**: Rotate camera around character
- **Mouse Scroll**: Zoom camera in/out
- **H Key**: Toggle instruction panel

## Troubleshooting

### Character Not Moving
- Check Console for errors
- Ensure CharacterController component is present
- Verify ground has a collider

### Objects Not Detected
- Check objects have "Interactable" tag
- Verify objects are within detection range (10 units)
- Check objects are in character's field of view (60°)

### Face Mesh Not Showing
- Face mesh is generated automatically
- Check FaceMesh GameObject under Head
- Verify SkinnedMeshRenderer has a mesh assigned

### Camera Issues
- Camera should follow character automatically
- Use right-click + drag to rotate
- Scroll to zoom in/out

## Customizing the Demo

### Change Number of Objects
Edit `DemoLauncher.cs`:
```csharp
int count = 8; // Change this number
```

### Change Detection Range
Select AICharacter > AIVisionSystem component:
- Adjust "Detection Range" slider

### Change Expression Speed
Select AICharacter > FaceExpressionController:
- Adjust "Expression Change Speed"

### Add More Features
- Add more interactable objects
- Create custom expressions
- Add sound effects
- Add particle effects on interaction

## Performance Tips

- The demo runs smoothly on most systems
- If performance is low, reduce number of objects
- Disable face mesh if not needed
- Reduce vision update frequency in AIVisionSystem

## Next Steps

After trying the demo:
1. Explore the scripts to understand how it works
2. Customize the character behavior
3. Add your own interactable objects
4. Import a better face mesh with blend shapes
5. Extend with your own features!

Enjoy the demo! 🎮

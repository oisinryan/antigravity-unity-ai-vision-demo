# 🚀 Launch the AI Vision Character Demo

## Quick Start (3 Steps)

### Step 1: Open Unity
1. Open Unity Hub
2. Open this project (`C:\GIT\Unity`)

### Step 2: Setup Demo
**Option A: Using Menu (Easiest)**
- In Unity, go to: **AI Vision Demo > Setup Demo Scene**
- Done! ✅

**Option B: Manual Setup**
1. Create a new scene: File > New Scene > Basic (Built-in)
2. Save it: Ctrl+S, name it "AIVisionDemo"
3. Right-click in Hierarchy > Create Empty
4. Name it "DemoLauncher"
5. Add Component > Search "Demo Launcher"
6. Right-click DemoLauncher component > "Setup Demo Scene"

### Step 3: Press Play!
- Click the **Play button (▶️)** in Unity
- The demo will launch automatically!

## What Happens

When you press Play:
1. ✅ Ground plane is created
2. ✅ AI Character spawns with vision system
3. ✅ 8 colorful interactable objects appear in a circle
4. ✅ Camera positions for optimal view
5. ✅ UI instructions appear on screen
6. ✅ Character starts detecting and interacting!

## Controls

| Key | Action |
|-----|--------|
| **WASD** / **Arrow Keys** | Move character |
| **Space** | Jump |
| **Right Mouse + Drag** | Rotate camera |
| **Mouse Scroll** | Zoom camera |
| **H** | Toggle instructions |

## Demo Features

### Automatic AI Behavior
- 🔍 **Vision Detection**: Continuously scans for objects
- 🚶 **Auto Movement**: Moves towards detected objects
- 🤝 **Auto Interaction**: Interacts when close enough
- 😊 **Facial Expressions**: Changes based on state
  - Surprised when detecting
  - Smile when interacting
  - Neutral when idle

### Visual Features
- Colorful glowing objects
- Smooth camera following
- Real-time vision visualization (in Scene view)
- On-screen instructions

## Troubleshooting

### "Demo scene setup complete" but nothing happens?
- **Solution**: Press Play! The setup creates the scene, but you need to press Play to see it in action.

### Character not moving?
- Check Console (Window > General > Console) for errors
- Ensure you pressed Play
- Verify CharacterController component exists

### Objects not detected?
- Objects should be within 10 units of character
- Check objects have "Interactable" tag
- Verify AIVisionSystem component is on character

### Want to restart demo?
- Stop Play mode
- Delete all GameObjects in Hierarchy
- Run "Setup Demo Scene" again
- Press Play

## Customization

Want to customize? Check these files:
- `DemoLauncher.cs` - Change number of objects, colors, etc.
- `AIVisionSystem.cs` - Adjust detection range, FOV
- `FaceExpressionController.cs` - Change expression settings

## Need Help?

- Check `DEMO-INSTRUCTIONS.md` for detailed guide
- Check Console window for error messages
- Use Unity menu: **AI Vision Demo > Quick Start Guide**

## Enjoy! 🎮

The character will automatically explore, detect objects, and interact with them. Watch the AI vision system in action!

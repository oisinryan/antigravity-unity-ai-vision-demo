# Quick Start Guide - AI Vision Character

## 5-Minute Setup

### Step 1: Open Unity Project
1. Open Unity Hub
2. Click "Add" and select this folder (`C:\GIT\Unity`)
3. Open the project (Unity will import assets)

### Step 2: Create a New Scene
1. File > New Scene
2. Choose "Basic (Built-in)" or "3D"
3. Save the scene (Ctrl+S) as "AIVisionDemo"

### Step 3: Auto-Setup the Scene
1. Right-click in Hierarchy > Create Empty
2. Name it "SceneSetup"
3. In Inspector, click "Add Component"
4. Search for "Scene Setup" and add it
5. Right-click the SceneSetup component
6. Click "Setup Scene"

**Done!** Your scene now has:
- ✅ Ground plane
- ✅ AI Character with vision system
- ✅ 5 interactable objects
- ✅ Proper lighting

### Step 4: Test It Out
1. Press Play (▶️)
2. Use **WASD** to move the character manually
3. Watch the character automatically detect and move towards objects
4. When close to an object, it will interact automatically

## Manual Controls

- **W/A/S/D** or **Arrow Keys**: Move character
- **Space**: Jump
- **Space** (while selected): Trigger manual detection

## What to Expect

1. The character will continuously scan for objects tagged "Interactable"
2. When an object is detected, you'll see yellow debug lines in Scene view
3. The character will automatically move towards detected objects
4. When within 2 units, the character stops and interacts
5. Interactable objects will change color and rotate when interacted with

## Troubleshooting

**Character not moving?**
- Check Console for errors
- Ensure CharacterController component is present
- Verify ground has a collider

**Objects not detected?**
- Check objects have "Interactable" tag
- Verify objects are within 10 units
- Check objects are in front of character (60° field of view)

**Need help?**
- See `README-AI-Character.md` for detailed documentation
- Check Console window for debug messages

## Next Steps

1. **Customize**: Edit scripts to change behavior
2. **Add Objects**: Create more interactable objects
3. **Extend**: Add your own interaction logic
4. **Learn**: Read the code comments for implementation details

Enjoy your AI vision character! 🎮

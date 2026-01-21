# Adding a Rigged Face Mesh to Your Character

This guide explains how to add a rigged face mesh with blend shapes to your AI character.

## Quick Setup

### Option 1: Automatic Setup (Recommended for New Characters)

1. Use the `SceneSetup` script:
   - Right-click in Hierarchy > Create Empty
   - Add `SceneSetup` component
   - Right-click component > "Setup Scene"
   - This automatically creates a character with a basic face mesh

### Option 2: Add to Existing Character

1. Select your character GameObject
2. Add `FaceMeshSetupHelper` component
3. Right-click the component > "Setup Face Mesh on Character"
4. A basic face mesh will be generated automatically

## Using an Imported Face Mesh

### Step 1: Import Your Face Mesh

1. Import your face mesh asset (FBX, OBJ, etc.) into Unity
2. Place it in `Assets/Models/` or similar folder
3. Ensure the mesh has:
   - Blend shapes configured
   - Proper UV mapping
   - Skinned mesh renderer setup

### Step 2: Configure the Face Mesh

1. Find the `FaceMesh` GameObject under your character's Head
2. Select it and find the `SkinnedMeshRenderer` component
3. Drag your imported mesh to the "Mesh" field
4. Assign materials as needed

### Step 3: Configure Blend Shapes

1. Select the `FaceMesh` GameObject
2. In the `FaceMeshController` component:
   - The script will automatically detect all blend shapes
   - Check the Console for a list of detected blend shapes
   - Configure expression presets in the Inspector

### Step 4: Set Up Expressions

1. In `FaceMeshController`, expand "Expression Presets"
2. Add expressions with their blend shape values
3. Common blend shape names:
   - `mouthSmile`, `mouthFrown`, `mouthOpen`
   - `eyeSquint`, `eyeWide`, `eyeBlink`
   - `browUp`, `browDown`
   - `jawOpen`, `cheekPuff`

## Scripts Overview

### FaceMeshController.cs
- Controls blend shapes and facial expressions
- Automatically detects available blend shapes
- Smoothly interpolates between expressions
- Methods:
  - `SetBlendShape(string name, float value)` - Set individual blend shape
  - `SetExpression(string name)` - Set a preset expression
  - `ResetExpression()` - Reset all blend shapes to zero

### FaceExpressionController.cs
- High-level controller that responds to character state
- Automatically changes expressions based on:
  - Character movement (idle, walking, running)
  - Object detection (surprised expression)
  - Interactions (smile expression)
- Can be triggered manually or work automatically

### FaceMeshGenerator.cs
- Utility to generate a basic face mesh for testing
- Creates a simple skinned mesh with bone structure
- Use this if you don't have an imported face mesh yet

### FaceMeshSetupHelper.cs
- Helper script to quickly add face mesh to existing characters
- Use context menu: "Setup Face Mesh on Character"

## Expression Presets

Default expressions included:
- **Smile**: `mouthSmile` + `eyeSquint`
- **Sad**: `mouthFrown` + `browDown`
- **Surprised**: `mouthOpen` + `browUp` + `eyeWide`

### Creating Custom Expressions

1. Select the character with `FaceMeshController`
2. In Inspector, expand "Expression Presets"
3. Click "+" to add new expression
4. Set the expression name
5. Add blend shapes and their values (0-1 range)

Example:
```
Expression Name: "Happy"
Blend Shapes:
  - mouthSmile: 1.0
  - eyeSquint: 0.7
  - cheekPuff: 0.3
```

## Programmatic Control

### Set Expression from Code

```csharp
FaceMeshController faceController = GetComponent<FaceMeshController>();
faceController.SetExpression("Smile");
```

### Set Individual Blend Shape

```csharp
faceController.SetBlendShape("mouthSmile", 0.8f); // 80% smile
```

### Trigger Expression Temporarily

```csharp
FaceExpressionController expressionController = GetComponent<FaceExpressionController>();
expressionController.TriggerExpression("Surprised", 2f); // 2 second duration
```

## Integration with Character System

The face mesh automatically responds to:
- **Character Movement**: Changes expression based on speed
- **AI Vision Detection**: Shows "Surprised" when objects detected
- **Object Interaction**: Shows "Smile" when interacting

To disable automatic expressions:
- Uncheck "Auto Express" in `FaceExpressionController`

## Troubleshooting

### Face Mesh Not Showing
- Check that `SkinnedMeshRenderer` has a mesh assigned
- Verify materials are assigned
- Check that bones are properly set up

### Blend Shapes Not Working
- Ensure your imported mesh has blend shapes
- Check blend shape names match exactly (case-sensitive)
- Verify blend shape indices in the mesh

### Expressions Not Changing
- Check `FaceExpressionController` is on the character
- Verify `FaceMeshController` reference is assigned
- Check Console for error messages

### Getting Blend Shape Names
```csharp
FaceMeshController faceController = GetComponent<FaceMeshController>();
List<string> blendShapes = faceController.GetAvailableBlendShapes();
foreach (string name in blendShapes)
{
    Debug.Log(name);
}
```

## Recommended Face Mesh Assets

For best results, use face meshes with:
- ARKit/ARKit blend shapes (standard naming)
- FACS (Facial Action Coding System) blend shapes
- Custom blend shapes with descriptive names

Popular sources:
- Unity Asset Store face mesh assets
- Ready Player Me avatars
- Character Creator models
- Custom rigged models

## Next Steps

1. Import your face mesh asset
2. Configure blend shapes
3. Set up expression presets
4. Test expressions in Play mode
5. Customize expressions based on character behavior

Enjoy your expressive AI character! 😊

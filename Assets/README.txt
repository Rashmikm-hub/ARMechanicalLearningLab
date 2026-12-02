TRANSMISSION SYSTEM UNITY KIT
=============================

CONTENTS
- Original Tripo FBX model (35 segmented parts: tripo_part_0 through tripo_part_34)
- Original .fbm texture maps (basecolor, normal, roughness, metallic)
- Scripts/TransmissionSystemController.cs
  - Attractive runtime learning UI
  - Five learning sections
  - Five-question quiz
  - Whole-model auto rotation
  - Power transmission animation for assigned shafts/gears
  - Shift-fork movement demo

IMPORTANT
The FBX and its matching .fbm folder have intentionally kept their original names.
Keep them together in the same folder so Unity can find the texture images.

SETUP IN YOUR EXISTING AR PROJECT
1. Extract this kit.
2. Copy the complete Assets/TransmissionSystemKit folder into your Unity project's Assets folder.
3. Wait for Unity to import the FBX and textures.
4. Duplicate your working EngineScene and rename the duplicate TransmissionScene.
   This preserves the AR Session, XR Origin, AR camera and plane setup you already use.
5. Open TransmissionScene. Delete only the old engine model and engine-specific scripts/UI that you do not need.
   Keep the AR Session and XR Origin. Do not create a second camera or XR Origin.
6. Drag the imported FBX into the scene. Rename its scene instance to TransmissionSystem.
7. Set its position/scale/rotation so it is visible in front of the AR camera. Reuse the placement position/scale style from your working EngineScene.
8. Create an empty GameObject named TransmissionSystemManager.
9. Add TransmissionSystemController.cs to TransmissionSystemManager.
10. In the Inspector:
    - Model Root: drag the TransmissionSystem model root.
    - Input Shaft: drag the input shaft part from the expanded FBX hierarchy, if identifiable.
    - Counter Shaft: drag the countershaft part.
    - Output Shaft: drag the output shaft part.
    - Gear One / Gear Two: drag two gear transforms.
    - Shift Fork: drag the shift fork transform.
11. Enable Auto Rotation and set Auto Rotation Speed around 10–15.
12. Add TransmissionScene to File > Build Profiles > Scene List.
13. Ensure HomeScene is also in the Scene List.

ANIMATION NOTES
- Auto Rotation rotates the complete model for viewing. You can turn it on/off from the runtime menu.
- Power Transmission Demo rotates only the shaft/gear transforms you assign.
- Gear Shifting Demo moves the assigned Shift Fork along its local axis and returns it.
- If the part references are not assigned, the UI still works and whole-model rotation/lessons/quiz still work.
- The Tripo hierarchy uses generic names tripo_part_0 ... tripo_part_34, not semantic component names.
  Expand the FBX instance in Unity and identify the correct shaft/gear/fork meshes visually before assigning them.
- The demo rotations are illustrative. Set each part's local rotation axis in the Inspector/script if its model orientation differs.

UI
The script creates its Canvas and learning panels at runtime. Do not add another Canvas for this script.
If your project uses the New Input System only and UI clicks do not work, set
Project Settings > Player > Active Input Handling to Both, then restart Unity.

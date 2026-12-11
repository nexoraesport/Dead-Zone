# Android Technical Plan

## Target stack
- Unity 6
- Universal Render Pipeline (URP)
- C#
- Android build target
- Input abstraction designed for touch first, with editor keyboard/mouse support for development

## Project setup
1. Install Unity 6 through Unity Hub.
2. Add Android Build Support, Android SDK & NDK Tools, and OpenJDK modules.
3. Create a 3D URP project.
4. Set package identifier to a unique reverse-domain identifier before release.
5. Set minimum Android version after profiling the target device range.
6. Add scenes: Boot, MainMenu, Hospital_Chapter01.
7. Keep source assets in version control; avoid committing generated Library and Temp folders.

## Performance strategy
- Provide Low, Medium, and High quality presets.
- Use baked lighting for mostly static interiors where practical.
- Keep real-time lights and shadow casters limited on Low.
- Use LOD groups for environment props and occlusion culling for indoor spaces.
- Use texture compression appropriate to supported Android GPUs.
- Profile CPU, GPU, memory, and thermal behavior on physical devices.
- Treat stable frame pacing as more important than maximum visual effects.

## Controls
- Left touch region: movement joystick.
- Right touch region: camera look.
- Context interaction button: interact / use.
- Dedicated buttons only when needed by the current context.
- Sensitivity, invert look, and UI scale settings.

## Code architecture
- Player: movement, camera, input adapter.
- Interaction: interface-based interactables and raycast selection.
- Narrative: objective state, dialogue data, story flags.
- World: enemy perception and encounter controllers.
- Save: versioned save data and checkpoint state.
- UI: menus, HUD, subtitles, inventory.

## First implementation order
1. Create and configure the Unity URP project.
2. Add player movement and touch controls.
3. Build a greybox hospital route.
4. Add interaction and objective tracking.
5. Add one infected perception prototype.
6. Add dialogue/subtitle flow and first story sequence.
7. Profile and tune on real Android hardware.

## Build note
This repository is a source/design foundation, not a prebuilt APK. Unity Editor and Android Build Support are required to produce and test an installable build.

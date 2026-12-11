# Unity Setup — First Playable Blockout

## Required editor modules
Install Unity 6 through Unity Hub with:
- Android Build Support
- Android SDK & NDK Tools
- OpenJDK

Unity's official Unity 6 documentation covers Android toolchain updates and platform settings:
https://docs.unity.com/en-us/engine/6000.0/manual/whats-new/unity6

## Create the project
1. In Unity Hub, create a **3D (URP)** project.
2. Name it `DeadZone`.
3. Copy this repository's `Assets` folder into the new project's root (merge if prompted).
4. Open the project and wait for scripts to compile.
5. Create a scene named `Hospital_Chapter01` and save it under `Assets/Scenes/`.

## Assemble the first test scene
1. Create a Plane at (0, 0, 0), scale (4, 1, 8), and name it `HospitalFloor`.
2. Add Cube primitives for corridor walls and room partitions. Keep a clear route from the entrance to the emergency ward.
3. Create a Capsule at (0, 1, -8), name it `Player`, tag it **Player**, and add a CharacterController.
4. Add a child Camera at local position (0, 0.65, 0). Add `MobileFPSController` to Player and assign the Camera transform as Camera Pivot.
5. Add `PlayerInteractor` to the Camera.
6. Create an empty object named `NarrativeSystems` and add `ObjectiveManager`.
7. Create a Cube named `EvacuationRecord`, place it where the player can reach it, and add `StoryClue`.
8. Create a Capsule named `Infected_Test`, place it down the corridor, and add `InfectedPrototypeAI`.
9. Ensure walls and closed doors have colliders so the infected line-of-sight ray can be blocked.
10. Add a Canvas with a joystick background and handle on the left; add `MobileJoystick` to the background and assign the handle and Player.
11. Add a transparent Image on the right half of the screen; add `MobileLookPad` and assign Player.
12. Add an Interact UI Button and wire its OnClick to Camera > PlayerInteractor.TryInteract.
13. Add a UI Text for the current objective and assign it to ObjectiveManager.

## Important prototype limitations
- The infected uses direct movement and is only suitable for a simple corridor test. Complex rooms need navigation/pathfinding and obstacle avoidance.
- The clue currently writes its discovery text to the Unity Console; a dialogue/subtitle panel is the next UI task.
- This is a code foundation and scene assembly guide, not a compiled APK or finished 3D art.
- Use placeholder geometry first. Replace it with original environment art, animations, sound, and lighting after the interaction loop works.

## First test checklist
- Player moves with the left joystick.
- Dragging the right side rotates the view.
- Looking at the clue displays its interaction prompt.
- Pressing E in the Editor or tapping Interact logs the clue and updates the objective.
- The infected detects the player in its forward view and approaches.

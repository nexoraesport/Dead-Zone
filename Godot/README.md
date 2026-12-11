# DEAD ZONE — Godot Android prototype

This is the active Godot 4.7.2 project folder. The earlier Unity code remains in the repository as a preserved prototype/reference; it is not part of this Godot build.

## Prototype 0.1

- Procedurally assembled hospital corridor blockout.
- First-person player controller with keyboard/mouse support for desktop testing.
- Touch movement on the left side and touch camera look on the right side.
- Context interaction button and first story clue.
- Basic non-graphic infected pursuit prototype.
- Compatibility renderer selected for broader Android GPU support.
- GitHub Actions workflow that attempts to export an Android debug APK.

## Build

The workflow is at `.github/workflows/android-apk.yml`. Run it from the repository's **Actions** tab using **DEAD ZONE Android APK → Run workflow**. The APK is uploaded as a workflow artifact when the build succeeds.

The project uses Godot 4.7.2 and the matching official Android export templates. See the official Godot Android export and command-line export documentation before changing engine versions.

## Current limitations

This is an early greybox prototype, not a finished game. It uses generated primitive geometry and placeholder enemy visuals. It has not yet been tested on a physical Android device. Dialogue scenes, inventory, save/checkpoints, proper navigation, original models/materials, animation, sound, accessibility settings, and performance profiling remain future work.

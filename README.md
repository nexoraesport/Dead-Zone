# DEAD ZONE
### A story-driven first-person survival horror game for Android

**Tagline:** A STORY OF WHAT REMAINS

DEAD ZONE is a single-player, first-person survival horror project focused on a gripping mystery, meaningful choices, tense exploration, and believable world reactions. Every area should reveal story, create a decision, or introduce a new challenge.

## Current development direction

- **Active engine:** Godot 4.7.2
- **Target:** Android
- **Perspective:** First person
- **Structure:** Story campaign with connected, semi-open areas
- **Renderer:** Compatibility (mobile-focused baseline)
- **Language priority:** Turkish interface and subtitles
- **Development:** Source and Android build workflow maintained in this repository

The original Unity prototype is preserved under `Assets/` and `Docs/` as reference material. The active Godot project is in [Godot/](Godot/).

## Story premise

In 2034, forty-seven days after the outbreak, former emergency doctor Elias receives a radio transmission that appears to come from his missing sister. The message contains a private childhood detail—and a warning not to approach Sector 09. Elias follows the signal to discover what happened, who is broadcasting, and why the outbreak may not be what it seems.

## Core pillars

1. **Story first:** missions, clues, character conversations, and consequences keep the campaign moving.
2. **Survival with purpose:** resource gathering supports the story rather than replacing it.
3. **Reactive threats:** infected respond to the player's presence and choices.
4. **Meaningful decisions:** trust, information, and access can change depending on player actions.
5. **Mobile realism:** atmosphere, lighting, audio, and detailed environments are balanced against device performance.

## Active Godot prototype — 0.1

- Procedurally assembled hospital corridor blockout.
- First-person movement and camera.
- Touch movement and look controls.
- Context interaction button and first story clue.
- Basic non-graphic infected pursuit prototype.
- Android debug APK workflow through GitHub Actions.

### Get the Android build

1. Open the repository's **Actions** tab.
2. Select **DEAD ZONE Android APK**.
3. Choose **Run workflow**.
4. When the workflow succeeds, open its run and download the `DEAD-ZONE-Android-debug` artifact.

The APK is provided only if the cloud build completes successfully. The current prototype has not yet been tested on a physical Android device.

## Repository layout

- `Godot/` — active Godot Android project.
- `Godot/Scenes/` — prototype scenes.
- `Godot/Scripts/` — player, hospital, HUD, clue, and infected scripts.
- `.github/workflows/android-apk.yml` — automated Android build.
- `Assets/` — preserved original Unity prototype scripts.
- `Docs/` — story, game design, and original technical notes.

## Current limitations

This is an early greybox prototype, not a finished game. It uses generated primitive geometry and placeholder visuals. Dialogue cinematics, inventory, save/checkpoints, proper navigation, original models/materials, animation, sound, accessibility settings, and device performance profiling remain future work.

## Performance target

The project starts with the Compatibility renderer and simple geometry to provide a sensible baseline for entry-level Android devices. Visual quality will be expanded carefully after profiling on the target phone; high-end effects are not promised on low-memory hardware.

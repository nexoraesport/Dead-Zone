# DEAD ZONE
### A story-driven first-person survival horror game for Android

**Tagline:** A STORY OF WHAT REMAINS

DEAD ZONE is a single-player, first-person survival horror project focused on a gripping mystery, meaningful choices, tense exploration, and believable world reactions. The goal is not to make the player wander aimlessly: every area should reveal story, create a decision, or introduce a new challenge.

## Current direction
- Platform: Android
- Perspective: First person
- Structure: Story campaign with connected, semi-open areas
- Engine target: Unity 6 + Universal Render Pipeline (URP)
- Language priority: Turkish interface and subtitles
- Design priority: scalable visuals and stable performance on mobile

## Story premise
In 2034, forty-seven days after the outbreak, former emergency doctor Elias receives a radio transmission that appears to come from his missing sister. The message contains a private childhood detail—and a warning not to approach Sector 09. Elias follows the signal to discover what happened, who is broadcasting, and why the outbreak may not be what it seems.

## Core pillars
1. **Story first:** missions, clues, character conversations, and consequences keep the campaign moving.
2. **Survival with purpose:** supplies matter, but resource gathering supports the story rather than replacing it.
3. **Reactive threats:** infected respond to sound, visibility, and the player's choices.
4. **Meaningful decisions:** trust, information, and access can change depending on player actions.
5. **Mobile realism:** atmosphere, lighting, audio, animation, and detailed environments are balanced against device performance.

## First playable milestone — 0.1
- First-person movement controller
- Touch joystick and look-pad scripts
- Interaction raycast and interact button hook
- Story clue and objective update
- Basic infected perception prototype (sight and sound stimulus)
- One-click hospital greybox scene builder

## Start here
1. Install Unity 6 with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Create a **3D (URP)** project in Unity Hub.
3. Copy this repository's `Assets` folder into the new project's root.
4. Open the project and wait for scripts to compile.
5. In Unity, select **DEAD ZONE → Create Hospital Blockout**.
6. Open `Assets/Scenes/Hospital_Chapter01.unity` and press Play.

Detailed instructions and prototype limitations are in [Docs/UNITY_SETUP.md](Docs/UNITY_SETUP.md).

## Repository layout
- `Assets/Scripts/` — player, UI, interaction, narrative, and infected prototype scripts
- `Assets/Editor/` — editor tool that creates the hospital greybox scene
- `Docs/` — game design, story, Android plan, and setup notes

## Development status
The repository now contains the first code foundation and an Editor scene generator. It is **not yet a complete Unity project or a compiled APK**. The generated hospital is a greybox made from placeholder shapes; original art, animations, sound, navigation, subtitle UI, save/load, and device testing are still future tasks.

## Performance promise
Visual quality will be scalable. High-end lighting and effects are targets for capable devices; lower settings will prioritize stable frame rate and readability on entry-level Android phones.

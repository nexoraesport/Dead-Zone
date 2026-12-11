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
- Main menu and new game flow
- First-person mobile movement/look prototype
- One abandoned-hospital story level
- Basic infected AI prototype
- Interactions, clues, dialogue, and objective tracking
- Basic inventory and save/load foundation

## Repository layout
- `Assets/` — Unity scenes, scripts, prefabs, materials, audio, and UI
- `Docs/` — design, story, technical plan, and milestone notes
- `ProjectSettings/` — Unity project configuration (created in the Unity project)

## Development status
This repository currently contains the project foundation and design documentation. A playable Android build requires opening the project in Unity 6, importing the assets, configuring Android Build Support, and testing on a physical device. No APK is claimed to exist yet.

## Performance promise
Visual quality will be scalable. High-end lighting and effects are targets for capable devices; lower settings will prioritize stable frame rate and readability on entry-level Android phones.

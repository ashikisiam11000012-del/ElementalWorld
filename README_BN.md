# ELEMENTAL WORLD: Rise of the Heroes — Ultra Edition

Unity 2022.3 LTS / Unity 6 compatible starter project structure.
Target: Android + Windows PC. Render pipeline: URP.

## Setup
1. Install Unity Hub and Unity 2022.3 LTS (or Unity 6) with Android Build Support if needed.
2. Extract this ZIP.
3. Unity Hub > Add > Add project from disk > select this folder.
4. Wait for package import and shader compilation.
5. Open `Assets/Scenes/Main.unity` if it exists. Otherwise create a scene and use:
   `Elemental World > Build Ultra Demo Scene`.
6. Press Play.

## Controls
PC:
- WASD move, Shift sprint, Space jump
- Right mouse drag camera
- Left mouse sword attack
- Q elemental spell
- 1/2/3/4 select Fire/Water/Ice/Lightning
- E interact / collect
- F lock-on nearest enemy
- Esc unlock cursor

Android:
- Use the on-screen mobile HUD created by the scene builder.
- Left virtual joystick moves; buttons Jump, Attack, Magic, Lock-on.
- Touch camera drag on the right half of the screen.

## Build APK
File > Build Settings > Android > Switch Platform.
Player Settings: Landscape, ARM64, package identifier e.g. `com.yourstudio.elementalworld`.
Add Main scene to Build Settings. Build APK.
Android SDK/NDK/OpenJDK must be installed from Unity Hub.

## Build PC
File > Build Settings > Windows, Mac, Linux > Windows x86_64 > Build.

## What is included
- Procedural terrain mesh with hills, trees, rocks, river strip and lighting
- Third-person movement, camera orbit and enemy lock-on
- Melee combo, elemental projectile, enemy AI, boss health and damage
- Player stats, stamina, XP, level-up, inventory, pickups and quests
- Save/load, day/night cycle, weather particles, HUD and mobile touch controls
- Editor menu to create a demo scene and configure core objects

## Important scope note
This is an expanded playable prototype foundation, not a finished AAA open-world game or a ready-built APK. It uses generated placeholder geometry/materials. High-quality hero/enemy models, animation clips, authored terrain, sound, voice, story cinematics and polished content require separate original or licensed assets and production work. “Ultra” settings should be tuned per device; Android may need lower render scale and texture sizes.

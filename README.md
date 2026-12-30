# ELEMENTAL WORLD: Rise of the Heroes
A Unity URP third-person fantasy RPG starter project (Android + PC).

## Requirements
- Unity 2022.3 LTS or Unity 6 (URP project)
- Android Build Support for APK builds
- Input System package is NOT required; scripts use the classic Input API.
- Create a new 3D (URP) project, then copy the `Assets/ElementalWorld` folder into it.

## Quick setup
1. Create a new Unity URP project.
2. Copy `Assets/ElementalWorld` into your project's `Assets` folder.
3. Create a scene named `Main`.
4. Create a Plane at (0,0,0), scale it to (8,1,8). Add a few cubes/spheres as scenery.
5. Create a Capsule named `Player` at (0,1,0). Add a `CharacterController`.
6. Add `PlayerController`, `PlayerCombat`, and `PlayerStats` to Player.
7. Create a Camera, add `ThirdPersonCamera`, and drag Player into its `Target`.
8. Create a Capsule named `Enemy` at (0,1,5). Add a `CharacterController`, `EnemyAI`, and `EnemyStats`.
9. Create an empty GameObject named `GameManager`; add `GameManager`.
10. Create a Canvas. Add a Text (Legacy) label and connect it to `HUDController.HealthText` and `HUDController.StatusText`.
11. Add `HUDController` to Canvas and connect Player's `PlayerStats` and `PlayerCombat`.
12. Press Play. PC: WASD, mouse, Space, left mouse, Q. Android: on-screen buttons can call the public methods `MobileMove`, `MobileAttack`, `MobileCast`, and `MobileJump`.

## Mobile UI
For a quick touch UI, create four UI Buttons and wire their OnClick events:
- Attack -> `PlayerCombat.Attack()`
- Magic -> `PlayerCombat.CastElemental()`
- Jump -> `PlayerController.Jump()`
For movement, use a UI joystick plugin or call `PlayerController.MobileMove(Vector2)` from a joystick drag script.
The built-in on-screen controls are intentionally simple and avoid external dependencies.

## Build
### Android
File > Build Settings > Android > Switch Platform. Set orientation to Landscape.
Set Package Name under Player Settings, add `Main` to Scenes In Build, then Build APK.

### PC
File > Build Settings > Windows, Mac, Linux > choose target, add `Main` to Scenes In Build, then Build.

## Notes
This is a playable starter foundation, not a finished commercial-scale open world. Character models, animation clips, terrain textures, music, voice acting, quests, save slots, and authored level content should be added as assets/content. Use licensed or original assets.

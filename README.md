# Cat Tower

Cat Tower is a cat-themed tower defense concept where enemy cats charge the yarn vault while tower cats defend lanes.

## Current state

This repository now contains **two layers**:

1. **Legacy console prototype** (root `Program.cs` + `Game/*`) for pure logic simulation.
2. **Unity-ready gameplay scaffold** under `Unity/CatTower/Assets/Scripts` with `MonoBehaviour` components for lanes, enemies, towers, and projectiles.

## Unity scripts added

- `GameManager` — wave spawning, active enemy tracking, rewards, and life loss.
- `LanePath` — spawn and base points plus movement direction helpers.
- `EnemyCatController` — enemy movement, distraction behavior, breach, and health.
- `TowerCatController` — targeting and firing logic.
- `Projectile` — homing hit behavior and damage delivery.

## How to use in Unity (quick start)

1. Create a new **Unity 2D** project.
2. Copy `Unity/CatTower/Assets/Scripts` into your Unity project's `Assets/Scripts` folder.
3. In a scene, create:
   - 3 lane GameObjects with `LanePath` (assign `spawnPoint` and `basePoint` transforms).
   - A `GameManager` GameObject (assign lane references, enemy prefabs, and tower references).
   - Enemy prefabs for stray and ninja cats using `EnemyCatController`.
   - Tower prefabs using `TowerCatController` and a projectile prefab with `Projectile`.
4. Press Play.

## Notes

- This is code scaffold + gameplay logic, not a full exported Unity project with art assets and baked scenes.
- Cat distraction behavior is already integrated (`EnemyCatController`) so enemies occasionally pause as if distracted by a laser dot.

## Legacy console run

If you still want the text simulation:

```bash
dotnet run
```

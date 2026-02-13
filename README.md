# Cat Tower

A starter prototype for **Cat Tower**, a tower-defense game concept where enemy cats attack while tower cats defend strategic lanes.

## What’s implemented

- Tick-based combat simulation with three lanes.
- Enemy cat archetypes (Stray Cat Raider and Ninja Cat).
- Cat-themed behavior mechanic: enemies can become distracted (laser dot effect), pausing movement.
- Tower cat archetypes with range, damage, and cooldown.
- Win/lose condition with lives and fish-treat rewards.

## Run

```bash
dotnet run
```

## Why this maps well to Unity

The prototype logic is organized into engine-agnostic domain classes (`CatTowerGame`, `EnemyCat`, `TowerCat`) so you can port each class to Unity `MonoBehaviour` systems:

- `EnemyCat` -> enemy prefab behavior/state component
- `TowerCat` -> tower prefab targeting/attack component
- `CatTowerGame` -> wave manager and game-state service

From here, the next step is to attach this logic to Unity scene objects and animate the distraction events, attacks, and breaches.

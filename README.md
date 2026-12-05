# AFTER ZERO

**A 2D top-down zombie survival shooter built with Godot 4 .NET and C#.**

After Zero is a pixel-art survival game set in an abandoned city overrun by zombies. Fight through increasingly difficult waves, manage your resources, and survive in an environment where visibility is limited.

> When the world goes dark, survival becomes a matter of what you can see.

## About

After Zero is a personal game development project focused on building a modular and maintainable 2D game while exploring gameplay programming, enemy AI, game architecture, and visual design.

The game features mouse-based aiming, a directional vision system, and wave-based zombie survival.

## Planned Features

- [x] Basic player movement
- [ ] Mouse-based aiming
- [ ] Weapon and shooting system
- [ ] Bullet mechanics
- [ ] Zombie AI and pathfinding
- [ ] Directional vision and darkness system
- [ ] Wave-based enemy spawning
- [ ] Health and damage system
- [ ] Ammo and reloading
- [ ] Score and progression system
- [ ] Main menu and game-over screen

## Tech Stack

| Technology | Purpose |
|---|---|
| Godot 4 .NET | Game engine |
| C# | Gameplay programming |
| Git & GitHub | Version control |
| Pixel Art | Visual direction |

## Project Structure

```text
AfterZero/
│
├── Assets/
│   ├── Sprites/
│   ├── Tilesets/
│   ├── Audio/
│   └── Fonts/
│
├── Scenes/
│   ├── Game/
│   │   ├── Game.tscn
│   │   └── Game.cs
│   │
│   ├── World/
│   │   ├── World.tscn
│   │   └── World.cs
│   │
│   ├── Player/
│   │   ├── Player.tscn
│   │   └── Player.cs
│   │
│   ├── Enemies/
│   └── UI/
│
├── Scripts/
│   ├── Autoloads/
│   │   ├── Globals.cs
│   │   └── SignalBus.cs
│   │
│   └── Components/
│       ├── Health/
│       ├── Hurtbox/
│       └── Hitbox/
│
├── Resources/
└── project.godot
```

## Architecture

The project follows a modular approach to keep gameplay systems organised and reusable.

- **Scenes:** Contain individual game objects and their scene-specific behaviour.
- **Autoloads:** Handle globally accessible systems and shared game state.
- **Components:** Provide reusable functionality that can be shared between different game objects.
- **Resources:** Store reusable game data and custom resource definitions.

## Development Status

**Currently in development.**

The project is in its early development stage. The current focus is on establishing the player foundation before moving into combat mechanics, enemy behaviour, and the vision system.

## Project Goals

- Build a complete and playable 2D survival game.
- Practise modular and reusable game architecture.
- Explore enemy AI, combat systems, and game mechanics.
- Improve C# and Godot development skills.
- Create a polished game development portfolio project.

## Author

**Angad Singh Saini**

- GitHub: [Angad-Saini](https://github.com/Angad-Saini)

---

*After Zero — Survive what remains.*
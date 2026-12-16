<div align="center">

![Just Run](docs/images/banner.png)

**A first-person parkour prototype built in Unity.**
Run, sprint, jump, shoot and shove your way around a physics sandbox.

![Unity](https://img.shields.io/badge/Unity-2021.3.28f1_LTS-000000?logo=unity&logoColor=white)
![Language](https://img.shields.io/badge/C%23-9.0-239120?logo=csharp&logoColor=white)
![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20macOS%20%7C%20Linux-lightgrey)

</div>

---

## About

*Just Run* is a small Unity project that grew out of a game-design basics course. It contains a
first-person controller, a handful of physics and combat building blocks, and a prototype test
level. It is a learning project and a playground rather than a finished game.

> **Screenshots / GIFs:** gameplay captures aren't in the repo yet. Drop them in
> [`docs/images/`](docs/images) and reference them here.

## Features

- **First-person controller**: walk, sprint, jump and mouse-look on a `CharacterController`.
- **Physics interaction**: push rigidbodies with a forward raycast and press world buttons.
- **Projectiles**: fire physics projectiles that despawn automatically.
- **Enemies**: NavMesh chasers with simple health that die when hit by bullets.
- **Hover pads**: raycast-driven upward impulses for launching objects.
- **Prototype test level** with grid-textured materials for quick blockouts.

## Controls

![Controls](docs/images/controls.png)

| Input | Action |
| --- | --- |
| `W` `A` `S` `D` | Move |
| `Left Ctrl` | Sprint (12 → 18 units/s) |
| `Space` | Jump (grounded only) |
| Mouse | Look (cursor is locked while playing) |
| Left mouse button | Push the object in front of you / press a `button`-tagged object |
| Right mouse button | Shoot a projectile |

## Getting started

**Requirements:** [Unity Hub](https://unity.com/download) and Unity **2021.3.28f1** (newer 2021.3 LTS
releases should also open the project).

```bash
git clone https://github.com/jahankg/Just-Run.git
```

1. In Unity Hub choose **Add → Add project from disk** and select the cloned folder.
2. Open the project. Unity regenerates `Library/` on first launch, which can take a few minutes.
3. Open `Assets/_Project/Scenes/Parkour.unity` and press **Play**.

## Project structure

```text
Just-Run/
├── Assets/
│   ├── _Project/              # Everything written for this game
│   │   ├── Materials/
│   │   ├── Scenes/            # Parkour.unity
│   │   └── Scripts/           # JustRun.Runtime assembly
│   ├── ThirdParty/
│   │   └── Ciathyza/          # Gridbox prototype materials
│   ├── Editor/                # Editor-only helpers (CrossPlatformInput)
│   └── Standard Assets/       # Unity Standard Assets (cameras, characters, input, utility)
├── Packages/                  # manifest.json + lockfile
├── ProjectSettings/
└── docs/images/               # README imagery
```

`Assets/_Project` keeps first-party content together at the top of the Project window and apart from
third-party code. `Standard Assets` stays under its original name because Unity compiles that folder
first.

## Scripts

![Script overview](docs/images/script-overview.png)

All gameplay scripts are in the `JustRun` namespace and compile into the `JustRun.Runtime`
assembly definition.

| Script | Purpose |
| --- | --- |
| `Movement` | Walk, sprint, jump and gravity via `CharacterController` |
| `MouseLook` | Camera pitch plus player yaw; locks the cursor |
| `RaycastForward` | Forward ray that pushes rigidbodies and triggers `button`-tagged objects |
| `ShootProjectile` | Spawns a projectile and launches it along the camera's forward vector |
| `EnemyHealth` | Takes damage from objects tagged `bullet`; destroys itself at 0 HP |
| `EnemyChase` | Sets a `NavMeshAgent` destination to the player every frame |
| `PhysicsLevitate` | Applies an upward impulse when the downward ray hits something |
| `Despawner` | Destroys its GameObject after a delay |
| `ResetSceneOnPlayerContact` | Reloads the first scene when the player touches it |

## Prototype materials

The test level uses the free *Gridbox Prototype Materials* so blockouts stay readable.

![Prototype materials](docs/images/prototype-materials.png)

## Tech

- Unity 2021.3.28f1 LTS, built-in render pipeline
- C# with the legacy Input Manager
- Packages: Cinemachine, ProBuilder, Timeline, TextMeshPro, uGUI, Visual Scripting, Test Framework

## Contributing

Issues and pull requests are welcome. Please keep `.meta` files committed alongside their assets and
avoid committing `Library/`, `Temp/`, `Logs/`, `obj/` or `UserSettings/` (already in `.gitignore`).
For smarter merging of scenes and prefabs, point Git at Unity's YAML merge tool, which
`.gitattributes` is already set up for:

```bash
git config merge.unityyamlmerge.name "Unity SmartMerge"
git config merge.unityyamlmerge.driver '"<path to UnityYAMLMerge>" merge -p %O %B %A %A'
```

## Credits and licensing

- Gridbox Prototype Materials by Ciathyza: `Assets/ThirdParty/Ciathyza`
- Unity Standard Assets: `Assets/Standard Assets`

Third-party assets remain under their original licenses. Project code has no license file yet, so
all rights are reserved until one is added.

<div align="center">

![Just Run](docs/images/banner.png)

**A first-person parkour prototype built in Unity.**
Run, sprint, jump, shoot and shove your way around a physics sandbox.

![Unity](https://img.shields.io/badge/Unity-2021.3_LTS-000000?logo=unity&logoColor=white)
![Language](https://img.shields.io/badge/C%23-9.0-239120?logo=csharp&logoColor=white)
![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20macOS%20%7C%20Linux-lightgrey)

</div>

---

## About

*Just Run* is a small Unity project with a first-person controller, a handful of physics and combat
building blocks, and a prototype test level. It is a learning project and a playground rather than a
finished game.

## Features

- **First-person controller**: walk, sprint, jump and mouse-look on a `CharacterController`.
- **Physics interaction**: push rigidbodies with a forward raycast and press world buttons.
- **Projectiles**: fire physics projectiles with a cooldown; they despawn automatically.
- **Enemies**: NavMesh chasers with hit points that are damaged by bullets.
- **Hover pads**: raycast-driven upward impulses for launching objects.
- **Prototype test level** built from grid-textured materials.

## Requirements

- [Unity Hub](https://unity.com/download)
- Unity **2021.3.28f1** (any newer 2021.3 LTS release also works)
- A C# editor such as Visual Studio, Rider or VS Code (optional)

## Installation

```bash
git clone https://github.com/jahankg/Just-Run.git
```

1. In Unity Hub choose **Add → Add project from disk** and select the cloned folder.
2. Open the project. Unity regenerates `Library/` on first launch, which can take a few minutes.
3. Open `Assets/_Project/Scenes/Parkour.unity` and press **Play**.

## Usage

![Controls](docs/images/controls.png)

| Input | Action |
| --- | --- |
| `W` `A` `S` `D` | Move |
| `Left Ctrl` | Sprint (12 → 18 units/s) |
| `Space` | Jump (grounded only) |
| Mouse | Look |
| `Esc` | Release the cursor; click to grab it again |
| Left mouse button | Push the object in front of you / press a `button`-tagged object |
| Right mouse button | Shoot a projectile |

To build a standalone player use **File → Build Settings**. `Parkour` is already in the scene list.

## Project structure

```text
Just-Run/
├── Assets/
│   ├── _Project/              # Everything written for this game
│   │   ├── Materials/
│   │   ├── Prefabs/           # Projectile
│   │   ├── Scenes/            # Parkour.unity
│   │   └── Scripts/           # JustRun.Runtime assembly
│   └── ThirdParty/
│       └── Ciathyza/          # Gridbox prototype materials
├── Packages/                  # manifest.json + lockfile
├── ProjectSettings/
└── docs/images/               # README imagery
```

`Assets/_Project` keeps first-party content together at the top of the Project window and apart from
third-party assets.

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
| `Despawner` | Destroys its GameObject after a delay |
| `EnemyHealth` | Takes damage from `bullet`-tagged objects or `TakeDamage`; destroys itself at 0 HP |
| `EnemyChase` | Keeps a `NavMeshAgent` heading for the player |
| `PhysicsLevitate` | Applies an upward impulse while something is below it |
| `ResetSceneOnPlayerContact` | Reloads the current scene when the player touches it |

## Prototype materials

The test level uses the free Gridbox prototype materials so blockouts stay readable.

![Prototype materials](docs/images/prototype-materials.png)

## Tips

- Tune the feel in the inspector: walk and sprint speed on `Movement`, sensitivity on `MouseLook`,
  force and cooldown on `ShootProjectile`.
- Enemies need a baked NavMesh (**Window → AI → Navigation**) and the `EnemyChase`, `EnemyHealth`
  and `NavMeshAgent` components on a rigidbody.
- Doors or switches opened by `RaycastForward` need the `button` tag and a `LiftDoor` method.
- Tag the player `Player` so enemies can find it and hazards can detect it.

## Contributing

Keep `.meta` files committed alongside their assets and don't commit `Library/`, `Temp/`, `Logs/`,
`obj/` or `UserSettings/` (all in `.gitignore`). For smarter merging of scenes and prefabs, point Git
at Unity's YAML merge tool; `.gitattributes` is already set up for it:

```bash
git config merge.unityyamlmerge.name "Unity SmartMerge"
git config merge.unityyamlmerge.driver '"<path to UnityYAMLMerge>" merge -p %O %B %A %A'
```

## Credits and licensing

- Gridbox Prototype Materials by Ciathyza: `Assets/ThirdParty/Ciathyza`

Third-party assets remain under their original licenses. The project code has no license file yet, so
all rights are reserved until one is added.

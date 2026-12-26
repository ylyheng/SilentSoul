# Silent Soul

Silent Soul is a first-person horror obstacle game built in **Unity 6**. Explore a dark environment, collect three artifacts, and place each one in its matching altar before the haunted dolls catch you.

**Course:** Fundamentals of Game Development  
**Institution:** Cambodia Academy of Digital Technology (CADT)  
## Project Information

| Item | Details |
| --- | --- |
| Project type | First-person horror game |
| Engine | Unity 6 |
| Editor version | `6000.3.8f1` |
| Language | C# |
| Platform | Windows |
| Main scene | `Assets/Scenes/Main.unity` |
| Repository | [ylyheng/SilentSoul](https://github.com/ylyheng/SilentSoul) |

## Gameplay

- Explore the environment with a lighter.
- Find and collect three artifacts.
- Insert each artifact into its matching altar.
- Fill all three altars to complete the game.
- Haunted dolls activate as you progress and use a Weeping Angel-style mechanic:
  - Dolls stop while they are visible to the player.
  - Dolls move toward the player when not seen.
  - Dolls catch and reload the scene if they get close enough.

The enemy count increases as the game advances: no dolls in Level 1, two dolls in Level 2, and three dolls in Level 3.

## Controls

| Key | Action |
| --- | --- |
| `W`, `A`, `S`, `D` | Move |
| `Mouse` | Look |
| `Left Shift` | Run |
| `Left Ctrl` | Crouch |
| `F` | Toggle lighter |
| `E` | Interact, collect, or insert an artifact |
| `Esc` | Unlock the cursor |
| `Left Click` | Lock the cursor |

## Installation

### Download the Windows build

1. Download [Silent Soul v1.0](https://github.com/ylyheng/SilentSoul/releases).
2. Extract the downloaded archive.
3. Run `.exe` from the extracted folder.
4. Keep the executable with all generated folders and files.

### Open in Unity

Requirements:

- Unity Hub
- Unity Editor `6000.3.8f1`
- Git

Clone and open the project:

```bash
git clone https://github.com/ylyheng/SilentSoul.git
```

1. In Unity Hub, select **Add** > **Add project from disk**.
2. Choose the cloned `SilentSoul` folder.
3. Open `Assets/Scenes/Main.unity`.
4. Press **Play**.

## Project Structure

```text
Assets/
├── Scenes/         Main menu, gameplay, lost menu, and recovery scenes
├── Scripts/
│   ├── Core/       Game state
│   ├── Enemy/      Doll AI and spawning
│   ├── Environment/Lighting effects
│   ├── Inventory/  Inventory and UI
│   ├── Items/      Interactions and artifacts
│   ├── Player/     Movement and camera
│   └── UI/         Menus and end credits
├── Resources/      Models and game assets
└── Prefabs/        Reusable game objects
Packages/
ProjectSettings/
```

Key systems include Rigidbody player movement, raycast interactions, NavMesh doll navigation, TextMesh Pro UI, and a UGUI-based menu and credits system.

## Team

| Name | Responsibility |
| --- | --- |
| San Chanthai | Player controls and lighting |
| Y Lyheng | Map design and UI |
| Sopheap Souchhy | Map and level design |
| THAL Sotarith | Game logic and README |

Lecturer: **Va Hongly**  
Teaching assistant: **Lim Chanvina**

## License

This project is for educational purposes as part of the Fundamentals of Game Development course at the Cambodia Academy of Digital Technology (CADT).

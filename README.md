# Silent Soul

**Silent Soul** is a first-person horror exploration game built with **Unity 6**. Explore a dark environment, collect artifacts, place them in their matching pockets, and escape the haunted dolls.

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
| Render pipeline | Universal Render Pipeline (URP) |
| Main gameplay scene | `Assets/Scenes/Main.unity` |
| Main menu scene | `Assets/Scenes/MainMenu.unity` |
| Repository | [ylyheng/SilentSoul](https://github.com/ylyheng/SilentSoul) |

## Gameplay

1. Use the handheld lighter to explore the environment.
2. Search for and collect the three artifacts.
3. Carry the artifacts to their matching pockets and insert them.
4. After the required pockets are filled, reach the final-door and void objective to escape.
5. Avoid the haunted dolls when they become active.

### Haunted Doll System

The dolls use a “Weeping Angel” mechanic:

- A doll stops moving when it is visible to the player.
- A doll moves toward the player when it is no longer visible.
- Two dolls are spawned after the second artifact is inserted.
- Three dolls are spawned after the third artifact is inserted.
- If a doll reaches the player, the game loads the lost-game menu.

## Controls

| Input | Action |
| --- | --- |
| `W`, `A`, `S`, `D` | Move |
| Mouse | Look around |
| `Left Shift` / `Right Shift` | Run |
| `Left Ctrl` | Crouch while held |
| `F` | Toggle the handheld lighter |
| `E` | Interact with, collect, or insert an artifact |
| `R` | Cycle through collected items |
| `Esc` | Release the mouse cursor |
| Left click | Lock the mouse cursor |

## Installation

### Run the Windows build

1. Open the [GitHub Releases page](https://github.com/ylyheng/SilentSoul/releases).
2. Download the latest Silent Soul Windows archive.
3. Extract the entire archive to a folder.
4. Run the `.exe` file inside the extracted folder.
5. Keep the executable with its generated data folders and files.

### Open and run the project in Unity

#### Requirements

- Windows 10 or later
- [Unity Hub](https://unity.com/download)
- Unity Editor `6000.3.8f1`
- Git

#### Setup

Clone the repository:

```bash
git clone https://github.com/ylyheng/SilentSoul.git
cd SilentSoul
```

Then:

1. Open Unity Hub.
2. Select **Add** > **Add project from disk**.
3. Choose the cloned `SilentSoul` folder.
4. Open the project with Unity Editor `6000.3.8f1`.
5. Wait for Unity to restore and import packages.
6. Open `Assets/Scenes/MainMenu.unity`.
7. Press **Play** in the Unity Editor.

To test the gameplay scene directly, open `Assets/Scenes/Main.unity` and press **Play**.

## Build for Windows

1. In Unity, open **File** > **Build Profiles**.
2. Select **Windows** as the target platform.
3. Confirm that the scenes in **Project Settings** > **Editor Build Settings** include:
   - `Assets/Scenes/Main.unity`
   - `Assets/Scenes/MainMenu.unity`
   - `Assets/Scenes/EndingCutScene.unity`
   - `Assets/Scenes/LostMenu.unity`
   - `Assets/Scenes/EndCreditScene.unity`
4. Select **Build** or **Build and Run**.
5. Choose an output folder and run the generated executable.

## Project Structure

```text
Assets/
├── Scenes/             Menus, gameplay, cutscene, and result scenes
├── Scripts/
│   ├── Core/           Shared game state
│   ├── Enemy/          Doll AI and spawning
│   ├── Environment/    Flickering lights and atmosphere
│   ├── Inventory/      Inventory and item UI
│   ├── Items/          Interactions and collectibles
│   ├── Player/         Movement, camera, and interaction
│   ├── UI/             Menus and end credits
│   └── manager/        Scene transitions
├── Prefabs/            Reusable gameplay objects
├── Resources/          Models and supporting assets
└── Audio/              Music, sound effects, and cutscenes
Packages/
ProjectSettings/
```

Key systems include Rigidbody character movement, raycast-based interaction, NavMesh navigation, TextMesh Pro, UGUI menus, and inventory events.

## Scene Flow

```text
MainMenu
  └── Main
       ├── EndingCutScene
       │    └── EndCreditScene
       └── LostMenu
            ├── Try Again -> Main
            └── Main Menu -> MainMenu

## License

This project was created for educational purposes as part of the Fundamentals of Game Development course at the Cambodia Academy of Digital Technology (CADT).

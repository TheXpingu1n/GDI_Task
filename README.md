# GDI Task

<div align="center">

**An endless 3D runner built in Unity**

[![Unity](https://img.shields.io/badge/Unity-6000.3.25f1-000000?style=for-the-badge&logo=unity&logoColor=white)](https://unity.com/)
[![Language](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Render Pipeline](https://img.shields.io/badge/URP-17.3.0-5C2D91?style=for-the-badge)](https://unity.com/srp/universal-render-pipeline)

*Run forward. Collect coins. Clear the enemies. Stay on the platforms.*

</div>

---

## 🎮 Gameplay

GDI Task is a fast-paced endless runner where every run is shaped by procedurally generated platforms. The player keeps moving forward while navigating normal, narrow, and moving tiles, collecting coins, and stomping enemies for bonus points.

| Feature | Details |
| :--- | :--- |
| **Infinite movement** | New tiles spawn ahead of the player while old tiles are cleaned up |
| **Double jump** | Chain two jumps to clear wider gaps and reach safety |
| **Dynamic platforms** | Normal, narrow, and horizontally moving tiles |
| **Enemies** | Patrol within tile bounds and can be defeated with a precise stomp |
| **Scoring** | Distance, coin collection, and enemy kills contribute to the final score |
| **Persistent high score** | The best run is saved locally with `PlayerPrefs` |
| **Complete UI** | Start menu, live HUD, game-over screen, and instant restart |

---

## 🕹️ Controls

| Action | Input |
| :---: | :--- |
| Move left / right | `A` / `D` or `←` / `→` |
| Jump / double jump | `Space` |
| Start / restart | On-screen button |

> **Tip:** Jump on an enemy to defeat it. Contact with an enemy's side is fatal.

---

## 🧩 Project structure

```text
GDI_Task/
├── Assets/
│   ├── Animators/          # Player and enemy animation controllers
│   ├── Models/             # Characters and 3D assets
│   ├── Prefabs/            # Player, enemies, coins, and platform tiles
│   ├── Scenes/             # Main Unity scene
│   └── Scripts/            # Gameplay, generation, UI, and audio systems
├── Packages/               # Unity package manifest
└── ProjectSettings/        # Unity project configuration
```

### Core scripts

- `MapGenerator.cs` — spawns and removes procedural platform tiles
- `PlayerMovement.cs` — controls forward motion, lateral movement, and double jumping
- `PlayerLife.cs` — handles falls, enemy collisions, stomps, and game over
- `EnemyMover.cs` — patrols enemies within the exact bounds of their tile
- `TileMover.cs` — creates horizontally moving platforms
- `ItemCollector.cs` — tracks and collects coins
- `GameUIManager.cs` — manages score, high score, panels, and scene restart
- `AudioManager.cs` — plays music and responsive sound effects

---

## 🚀 Getting started

### Prerequisites

- **Unity Hub**
- **Unity 6000.3.25f1** or a compatible Unity 6 editor
- A desktop target supported by the project

### Run locally

1. Clone the repository:
   ```bash
   git clone https://github.com/TheXpingu1n/GDI_Task.git
   cd GDI_Task
   ```

2. Open the project in Unity Hub.

3. Select **Assets → Scenes → SampleScene**.

4. Press **Play** in the Unity Editor.

---

## 🏗️ Built with

<div align="center">

| Unity 6 | C# | URP | TextMesh Pro |
| :---: | :---: | :---: | :---: |
| Engine | Gameplay | Rendering | Interface |

</div>

---

<div align="center">

**GDI Task** — made with Unity for the Game Design & Implementation course at FCIS-ASU.

</div>

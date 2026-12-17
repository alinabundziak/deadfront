<div align="center">

<img src="Assets/Sprites/UI/GameIcon.png" alt="Deadfront emblem" width="128">

# D E A D F R O N T

**The world has fallen. Hold the line.**

*A post-apocalyptic, real-time tactical strategy game built with Unity and C#.*

[![Unity](https://img.shields.io/badge/Unity-6.6-555555?style=flat-square&logo=unity)](https://unity.com/)
[![C%23](https://img.shields.io/badge/C%23-Gameplay%20Programming-512BD4?style=flat-square)](https://learn.microsoft.com/dotnet/csharp/)
[![Platform](https://img.shields.io/badge/Platform-Windows%20x64-368ace?style=flat-square)](#how-to-play)
[![Genre](https://img.shields.io/badge/Genre-Real--Time%20Strategy-b77d46?style=flat-square)](#the-battlefield)
[![Languages](https://img.shields.io/badge/Languages-EN%20%7C%20UA-7694ab?style=flat-square)](#features)

[Overview](#the-battlefield) · [Cards](#combat-deck) · [Controls](#controls) · [Architecture](#architecture) · [Run the game](#how-to-play)

<img src="Assets/Sprites/UI/Background.png" alt="Ruined city environmental artwork created for Deadfront" width="100%">

</div>

---

## The battlefield

**Deadfront** is a single-player 2D strategy game set in the ruins of a post-apocalyptic city. Deploy combat units, manage your energy, cast spells and defend your stronghold against a tactical computer opponent.

Two opposing armies, two roads and six defensive structures share one battlefield. Every card is a tactical decision: defend a threatened lane, pressure a weakened tower or save energy for a powerful counterattack.

Each match lasts up to **four minutes**. Destroy the enemy fortress to win immediately. If time runs out, the game compares destroyed towers and then remaining structure health; equal results lead to a draw.

<div align="center">
<table>
<tr>
<td align="center"><strong>04:00</strong><br>Match duration</td>
<td align="center"><strong>6</strong><br>Cards in the deck</td>
<td align="center"><strong>2</strong><br>Combat lanes</td>
<td align="center"><strong>1vAI</strong><br>Offline matches</td>
</tr>
</table>
</div>

## Features

- **Real-time tactics:** automatically moving and attacking units, target-specific combat and two defensive lanes.
- **Energy economy:** a limited regenerating resource shared by all card types, with faster regeneration in the final minute.
- **Rotating deck:** four available cards and a next-card preview.
- **Tactical AI:** evaluates available cards, reacts to threats, chooses lanes and uses spells under the same energy constraints as the player.
- **Responsive deployment:** placement on your own half, correction to nearby valid positions and ground-unit avoidance of friendly structures.
- **Original pixel-art world:** ruined city, animated fighters, spell effects and an illustrated arena border.
- **Interactive interface:** animated card hover, localized card information, energy bar, timer, health bars and pause menu.
- **Audio settings:** separate master, music and effects volume with persistent preferences.
- **Match recap:** comparative combat statistics, victory, defeat and draw screens, restart and return-to-menu options.
- **Localization:** English and Ukrainian.

## Combat deck

<div align="center">

<table>
<tr>
<td align="center" width="33%">
<img src="Assets/Sprites/Cards/WarriorCard.png" alt="Warrior card" width="145"><br>
<strong>WARRIOR</strong><br>
<sub>3 energy · Melee</sub><br>
Ground frontline fighter.
</td>
<td align="center" width="33%">
<img src="Assets/Sprites/Cards/ArcherCard.png" alt="Archer card" width="145"><br>
<strong>ARCHER</strong><br>
<sub>3 energy · Ranged</sub><br>
Long-range ground and air support.
</td>
<td align="center" width="33%">
<img src="Assets/Sprites/Cards/GolemCard.png" alt="Golem card" width="145"><br>
<strong>GOLEM</strong><br>
<sub>5 energy · Tank</sub><br>
Slow, durable building attacker.
</td>
</tr>
<tr>
<td align="center">
<img src="Assets/Sprites/Cards/DroneCard.png" alt="Drone card" width="145"><br>
<strong>DRONE</strong><br>
<sub>4 energy · Aerial</sub><br>
Flies over ground obstacles.
</td>
<td align="center">
<img src="Assets/Sprites/Cards/FireballCard.png" alt="Fireball card" width="145"><br>
<strong>FIREBALL</strong><br>
<sub>4 energy · Damage</sub><br>
Area-of-effect attack spell.
</td>
<td align="center">
<img src="Assets/Sprites/Cards/HealCard.png" alt="Heal card" width="145"><br>
<strong>HEAL</strong><br>
<sub>3 energy · Support</sub><br>
Restores friendly health over time.
</td>
</tr>
</table>

</div>

Card and unit attributes are configurable through Unity ScriptableObjects, allowing balancing without rewriting combat logic.

## Art direction

The visual identity combines gritty pixel art, damaged military hardware, abandoned streets, rusted steel and opposing red/blue team accents.

<div align="center">
<table>
<tr>
<td align="center"><img src="Assets/Sprites/Arena.png" width="210" alt="Battlefield artwork"><br><sub>Battlefield concept</sub></td>
<td align="center"><img src="Assets/Sprites/UI/ArenaFrame.png" width="210" alt="Decorative zombie arena frame"><br><sub>Environmental border</sub></td>
</tr>
</table>
</div>

<!-- Add current in-game screenshots under docs/media/ when available:
     ![Main menu](docs/media/main-menu.png)
     ![Gameplay](docs/media/gameplay.png)
     ![Match results](docs/media/match-results.png)
-->

## Controls

| Input | Action |
| :--- | :--- |
| `1`–`4` | Select or deselect a card |
| Left mouse button | Select cards, deploy units or cast spells |
| Right mouse button | Cancel card selection |
| Hover over a card | Inspect its abilities and statistics |
| `Esc` | Pause or resume the match / return from pause settings |

## Architecture

The project separates game state, combat, card rules, AI, presentation and audio into dedicated components.

```mermaid
flowchart TD
    P["PlayerInputController"] --> C["CardSystem"]
    A["AIController"] --> C
    C --> E["EnergySystem"]
    C --> D["DeckManager"]
    C --> US["UnitSpawner"]
    C --> S["SpellEffect"]
    US --> U["Unit"]
    U --> M["UnitMovement"]
    U --> K["UnitCombat"]
    M --> L["ArenaLayout"]
    K --> H["Damageable"]
    S --> H
    T["Tower"] --> H
    H --> G["GameManager"]
    G --> UI["UIManager"]
    C --> ST["MatchStatistics"]
    H --> ST
    ST --> UI
    C -.-> AU["AudioManager"]
    K -.-> AU
```

| Component | Responsibility |
| :--- | :--- |
| `GameManager` | Match state, countdown, timer and victory conditions |
| `CardSystem`, `DeckManager`, `EnergySystem` | Shared card validation, deck rotation and energy economy |
| `Unit`, `UnitMovement`, `UnitCombat` | Unit lifecycle, navigation, targeting and attacks |
| `Damageable`, `Tower`, `Projectile` | Health, damage, defensive structures and projectiles |
| `AIController` | Score-based tactical decisions under the same game rules |
| `ArenaLayout`, `ArenaObstacle` | Field geometry, routes and valid deployment positions |
| `UIManager`, `CardInfoPanel`, `CardHoverEffect` | HUD, presentation and card inspection |
| `MatchStatistics` | Per-team match telemetry and post-match comparison |
| `AudioManager`, `LocalizationManager`, `PauseMenu` | Audio, localization, pause and settings |

## Technology stack

| Technology | Usage |
| :--- | :--- |
| Unity 6.6 (6000.6.2f1) | 2D game engine and editor |
| C# | Game logic, combat, AI and UI |
| ScriptableObjects | Reusable card and unit configurations |
| Animator / SpriteRenderer | 2D characters and animation states |
| TextMeshPro / Unity UI | Menus, card panel and HUD |
| Unity Editor scripts | Arena, animation, asset and balance setup tools |

## Project structure

```text
deadfront/
├── Assets/
│   ├── Animations/          # Unit and spell animation clips
│   ├── Audio/               # Music and sound effects
│   ├── Editor/              # Automated Unity setup utilities
│   ├── PrototypeGenerated/  # Prefabs and gameplay data
│   ├── Resources/           # Runtime resources
│   ├── Scenes/              # MainMenu and Arena
│   ├── ScriptableObjects/   # Configurable assets
│   ├── Scripts/             # Game systems and UI
│   ├── Settings/            # Render and build configuration
│   └── Sprites/             # Arena, buildings, cards and units
├── Packages/
├── ProjectSettings/
├── .gitignore
└── README.md
```

## How to play

### Windows build

Check the [Releases page](../../releases) for a packaged Windows version when available.

1. Download and extract the complete Windows build archive.
2. Open the game executable from the extracted folder.
3. Choose **Play** from the main menu.

Keep the executable together with its accompanying data folder and libraries.

### Run from source

1. Clone the repository:

   ```bash
   git clone https://github.com/alinabundziak/deadfront.git
   ```

2. Open the cloned project through Unity Hub with **Unity 6000.6.2f1** (or a compatible editor).
3. Let Unity import the assets and resolve the packages.
4. Open `Assets/Scenes/MainMenu.unity`.
5. Press **Play**.

To build a Windows executable, select the Windows profile under **File → Build Profiles**, include `MainMenu` at build index 0 and `Arena` at index 1, then create a 64-bit build.

## Development notes

Deadfront was developed as an individual educational Unity project originally called *Arcane Towers*. It focuses on component-based game architecture, real-time combat, data-driven balancing, rule-based AI and a consistent visual identity.

AI-assisted tools were used during development for programming support, artwork generation and iterative troubleshooting. Audio and other external resources may have their own licenses; source availability does not automatically grant redistribution rights to every asset.

## Українською

**Deadfront** — однокористувацька тактична 2D-гра в реальному часі. Гравець захищає власну фортецю, використовує бойові одиниці та заклинання, витрачає енергію та змагається з комп’ютерним противником.

Проєкт реалізовано на Unity та C# з окремими системами керування матчем, колодою карт, енергією, боєм, рухом військ, ШІ, звуком та інтерфейсом. Передбачено українську й англійську локалізації.

---

<div align="center">

<img src="Assets/Sprites/UI/GameIcon.png" width="48" alt="Deadfront">

**Developed by [alinabundziak](https://github.com/alinabundziak)**

*Hold the line. Survive the siege.*

</div>

<img width="3840" height="2160" alt="Reconnection" src="https://github.com/user-attachments/assets/f91df93f-1187-4e0c-81d6-d4c0a258abcb" />

# Reconnection

![Unity](https://img.shields.io/badge/Unity-6000.2.7f2-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-WebGL%20%7C%20PC-blue)
![Origin](https://img.shields.io/badge/Origin-Game%20Jam%202024-orange)

A 2D platformer-shooter with puzzle mechanics. Zombies don't just hunt people. They are tearing down buildings and cutting the networks. You have one mission: restore the connection.

Originally built for the **"New Year New Skills" game jam (2024)** by a team of four, then **refactored for this portfolio** (save system, event bus, interactables, audio).

**▶ Play in the browser:** [Unity Play](https://play.unity.com/en/games/1fadb09f-4e76-4788-b835-e124d2e97421/reconnection)

---

## Overview

| | |
|---|---|
| **Genre** | Platformer shooter with puzzles and a story |
| **Engine** | Unity 6 (6000.2.7f2), 2D |
| **Language** | C# (~1,200 lines across 26 scripts) |
| **Team** | 4 (*Villainous Brothers*) |
| **My role** | Programming, animation, voice acting |
| **Scenes** | Menu, Loading, Starting Cutscene, Game, Ending |

### Team

| Name | Role |
|---|---|
| Victor Mkrtchyan | Art, story |
| Vazgen Mashinyan | Art |
| **Babken Inants** | **Code, animation, voice acting** |
| Minas Sahakyan | Music, sound effects |

## Controls

| Key | Action |
|---|---|
| `A` `D` / `←` `→` | Move |
| `Left Shift` | Run |
| `Left Mouse` | Shoot |
| `R` | Reload |
| `1` / `2` | Switch to shotgun / MP5 |
| `F` | Pick up weapon or loot |
| `E` | Read note |
| `P` | Pause |
| `Esc` | Close puzzle or note · quit to menu from pause |

## Technical highlights

### Save / load system with an `ISaveable` interface
[`Saves`](Assets/Scripts/Managers/Saves.cs) serializes a single [`SaveData`](Assets/Scripts/SaveData.cs) object to `save.json` in `Application.persistentDataPath` using `JsonUtility`. Instead of one manager that knows about everything, any component that has state implements `ISaveable` (`SaveData` / `LoadData`) and writes or reads only its own slice:

| Component | Persists |
|---|---|
| `PlayerController` | Health, position |
| `PlayerGun` | Owned weapons, current weapon, magazine and reserve ammo |
| `UnvisibleWallsManager` | Current floor / progression gate |
| `FollowPlayer` | Camera snaps to the loaded position |

`Saves` discovers implementers with `FindObjectsByType<MonoBehaviour>(Include inactive)` on save and load, so adding a new saveable system needs no changes to the manager. A `Checkpoints` enum (`none`, `CutSceneLose`, `Game`) decides whether *Continue* resumes in the opening cutscene or the main scene; the save is deleted when the player finishes the game.

### Timeline-driven quick-time-event cutscene
The opening sequence is a Unity Timeline controlled from code by [`QTE`](Assets/Scripts/QTE.cs). A timeline signal starts a tug-of-war: a random key (`Space`, `Q`, `E` or `F`) must be mashed to fill a bar that drains at half the fill rate, sampled every 0.1 s. Reaching empty or full **jumps the playable director** to the matching outcome clip (player killed or zombie killed). The timeline is held in a short loop until the QTE resolves, losing writes a checkpoint and lets the player restart from the QTE with `Space`, and winning saves and loads the game scene.

### Weapons: data-driven hitscan
[`PlayerGun`](Assets/Scripts/Player/PlayerGun.cs) and [`Gun`](Assets/Scripts/Player/Gun.cs) separate behavior from configuration. Magazine size, cooldown, damage, range, sounds and animators live on the `Gun` component in the Inspector, so adding a weapon doesn't mean copying shooting code.

- Hits are resolved with `Physics2D.Raycast` on a dedicated enemy layer, in the direction the player faces.
- The shotgun is semi-automatic (`GetKeyDown`) and the MP5 is full-auto (`GetKey`), handled by one coroutine-based shooting loop.
- Reload moves rounds from reserve to magazine with per-weapon timing; empty-magazine clicks have their own sound and cooldown.
- Bullet casings are spawned by **animation events** (`Gun.SpawnBulletCase`), keeping VFX timing in the animation clip rather than in code.

### Zombie AI
[`ZombieAI`](Assets/Scripts/ZombieAI.cs) is deliberately simple but a bit more than "walk at the player":

- A serialized `prevZomb` reference makes a zombie wait until the one in front of it is dead, which makes a **horde that arrives in sequence** without a spawner or wave system.
- Contact damage is a coroutine started on `OnCollisionEnter2D` and cancelled on `OnCollisionExit2D`, so damage is applied on a fixed tick rather than per physics frame.
- Death freezes the Rigidbody and triggers the death animation, and the zombie stops reacting to the player.

### Puzzles and progression
- **Server riddles** ([`Server`](Assets/Scripts/Interactables/Server.cs)): rotate four tiles into the correct orientation. A "big server" requires a second server to be solved too before the door unlocks. Some riddles also switch the power lights, and a solved server enables [`ServerBlock`](Assets/Scripts/Interactables/ServerBlock.cs) components that flicker their displays with randomized sprite shuffling.
- **Combination lock** ([`Lock`](Assets/Scripts/Interactables/Lock.cs)): four symbol wheels wired at runtime to shared UI buttons through closures and listener reset, so one UI serves every lock in the level.
- **Floors and gating:** [`Teleport`](Assets/Scripts/teleport.cs) moves the player between floors with a transition animation, requires the linked server to be solved, and writes a checkpoint. [`UnvisibleWall`](Assets/Scripts/UnvisibleWall.cs) blocks progress until it has received N "loot / weapon collected" events and then opens the next area.
- **Interactables** (`Note`, `Loot`, `GunBox`, `Finish`) share the same proximity-hint pattern: trigger enter shows a prompt, `Update` listens for the key only while in range.

### Event bus and managers
A small static [`AllEvents`](Assets/Scripts/Managers/AllEvents.cs) (`OnTeleport`, `DeactivateUnvisibleWallEvent`) decouples floors, camera and progression gates. Singletons are limited to genuinely global services: [`AudioManager`](Assets/Scripts/Managers/AudioManager.cs), [`UIManager`](Assets/Scripts/Managers/UIManager.cs), `Saves` and the player.

### Audio
`AudioManager` persists across scenes (`DontDestroyOnLoad`) and supports **crossfading music**: `PlayMusic(clip, change: true)` fades the current track out, swaps the clip and fades the new one in, with configurable durations and volume. One-shot SFX are short-lived `AudioSource` objects destroyed by `AutoDestroyer`.

## Project structure

```
Assets/
├── Scripts/
│   ├── Managers/        Saves (+ ISaveable), AudioManager, UIManager, UnvisibleWallsManager, AllEvents
│   ├── Player/          PlayerController, PlayerGun, Gun
│   ├── Interactables/   Server, ServerBlock, Lock, Loot, Note, GunBox, Finish
│   ├── UI/              Menu, MenuButton
│   ├── Utilities/       AutoDestroyer, BackToMenu
│   └── ZombieAI, QTE, Teleport, FollowPlayer, UnvisibleWall, SaveData
├── Scenes/              Menu · Loading · Starting Cutscene · Game · Ending
├── Animations/          Player, Zombie, Weapons, CutScene, Transitions, Credits
├── Prefabs/ Sprites/ Sounds/ Signals/ Fonts/
```

## Getting started

1. Install **Unity 6000.2.7f2** via Unity Hub.
2. Clone the repo and add it in Unity Hub (*Add → Add project from disk*).
3. Open `Assets/Scenes/Menu.unity` and press **Play** to run from the main menu.

Saves are written to `save.json` in Unity's `persistentDataPath`. Delete that file to reset progress.

## Tech stack

- Unity 6, C#, Unity UI (uGUI), Timeline, Animator
- Unity 2D feature set (sprites, tilemap, 2D physics)
- Unity's legacy Input Manager

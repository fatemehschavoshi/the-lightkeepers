# The Lightkeepers

![Unity 6](https://img.shields.io/badge/Unity-6-222222?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Gameplay-512BD4?logo=csharp&logoColor=white)
![Genre](https://img.shields.io/badge/Genre-3D%20Adventure%20%26%20Platformer-0B7285)
![Platform](https://img.shields.io/badge/Platform-Windows%20x64-0078D4?logo=windows&logoColor=white)
![Version](https://img.shields.io/badge/Version-0.1.0%20Prototype-E49B24)

**The Lightkeepers** is a third-person, 3D adventure-platformer built with **Unity 6 and C#**. Explore atmospheric low-poly islands, collect scattered Light Orbs, and restore the daylight that once gave each place life. The current **v0.1.0 prototype** contains two playable areas: a desert island and a snowy village. More islands and mechanics are planned for later versions.

<p align="center">
  <img src="docs/images/main-menu.png" alt="The Lightkeepers main menu, with the last Lightkeeper standing beneath a moonlit desert sky" width="900">
</p>
<p align="center"><sub>The Lightkeepers — main menu from the Windows prototype</sub></p>

## The Story

Long ago, light and the four elements of nature held the world in balance. When that light faded, the islands fell silent and their paths disappeared into the dark.

You awaken as **the last Lightkeeper**, alone on an unfamiliar island. What remains of the world's light has been scattered into glowing orbs. Collecting them restores daylight and lets you move on to the next island.

Each island is a step in that larger journey. The desert and the winter village are the first places to reclaim. The current prototype follows the first two islands. Later chapters are planned to develop the story around the four elements and the lost balance of the world.

## Gameplay

In each playable level, collect **five Light Orbs**, then use the boat to travel onward. Exploration, platforming, and avoiding hazards make up most of the current gameplay.

- **Explore in third person.** Move, run, jump, and look around for orbs in the island's different corners.
- **Collect five Light Orbs.** The HUD tracks your progress from `0/5` to `5/5`.
- **Bring back daylight.** Collecting the final orb changes the sky from night to day and brightens the environment.
- **Continue by boat.** Once all five orbs have been collected, the boat becomes available for the journey onward.
- **Face environmental hazards.** Water hazards can send you back to a safe position; the desert level also includes a reactive cracked platform.
- **Avoid the ghosts.** The snowy island adds ghost encounters to its exploration challenge.

### From Darkness to Daylight

| Before: searching for the final light | After: the desert comes back to life |
|:---:|:---:|
| <img src="docs/images/level-01-gameplay-four-orbs-collected.png" alt="Dark desert gameplay with four of five Light Orbs collected" width="440"> | <img src="docs/images/level-01-world-restored.png" alt="Bright desert island after all five Light Orbs are collected" width="440"> |
| `4/5` collected — one orb remains. | `5/5` collected — the world brightens and the boat unlocks. |

I wanted collecting the orbs to affect the level itself, not just the HUD counter. In this prototype, finding the fifth orb triggers the switch from night to daylight.

## The Two Playable Islands

### Level 01 — The Desert Island

The journey begins among palm trees, sandy paths, ancient pyramids, and stone landmarks. This opening island introduces movement, exploration, Light Orbs, and the basic rhythm of restoring an area before moving on.

<p align="center">
  <img src="docs/images/level-01-desert-island-overview.png" alt="Overview of the desert island, showing pyramids, palm trees and coastline in Unity Scene view" width="820">
</p>
<p align="center"><sub>Level 01 layout — Unity Scene view</sub></p>

Once you have collected all five orbs, head to the boat and press **E** to board it. The boat carries the Lightkeeper toward the second island.

### Level 02 — The Snowy Village

The next island trades sand and pyramids for snow-covered cabins, pine trees, festive lights, and roaming ghosts. The familiar five-orb objective returns, but exploring the village means paying closer attention to its new threats.

<p align="center">
  <img src="docs/images/level-02-snowy-island-overview.png" alt="Overview of the snowy village island, with cabins and snow-covered pine trees in Unity Scene view" width="820">
</p>
<p align="center"><sub>Level 02 layout — Unity Scene view</sub></p>

| Arrival in the snowy village | After collecting all five orbs |
|:---:|:---:|
| <img src="docs/images/level-02-stage-entry.png" alt="The Lightkeeper arriving in the dark snowy village" width="440"> | <img src="docs/images/level-02-world-restored.png" alt="Bright winter village and the Lightkeeper after the fifth orb" width="440"> |
| The second island begins in darkness. | Daylight returns to the snow-covered village. |

### The Journey and Its Challenges

| Traveling to the next island | A ghost in the winter village |
|:---:|:---:|
| <img src="docs/images/level-01-boat-to-next-stage.png" alt="Lightkeeper aboard a wooden rowboat after completing the desert island" width="440"> | <img src="docs/images/level-02-ghost-enemy-encounter.png" alt="Lightkeeper encountering a black ghost near a snowy cabin" width="440"> |
| The boat connects the current stages. | Ghosts bring an extra challenge to Level 02. |

**End of the current prototype:** After Level 02, the game displays an **Update Required** screen. Stage 3 and later islands are planned for future updates and are not playable in v0.1.0.

<p align="center">
  <img src="docs/images/level-02-completion-update-required.png" alt="Update Required screen marking the end of the two-level prototype" width="760">
</p>

## Menus and Presentation

The game includes a splash screen, an animated loading screen, a main menu, settings for volume and graphics quality, a Light Orb HUD, and a pause menu. The prototype also has music and sound effects for exploration, pickups, hazards, and transitions.

| Splash screen | Loading screen |
|:---:|:---:|
| <img src="docs/images/the-lightkeepers-splash-screen.png" alt="The Lightkeepers splash screen shown in Unity" width="440"> | <img src="docs/images/loading-screen-runtime-progress.png" alt="Loading screen showing the Lightkeeper and a progress bar" width="440"> |

| Main menu settings | In-game pause menu |
|:---:|:---:|
| <img src="docs/images/main-menu-settings.png" alt="Main menu settings with volume and graphics quality controls" width="440"> | <img src="docs/images/level-01-pause-menu.png" alt="Pause menu with Resume, Settings and Main Menu buttons" width="440"> |

## Controls

| Action | Input |
|---|---|
| Move | `W` `A` `S` `D` |
| Look / rotate camera | Mouse |
| Jump | `Space` |
| Sprint | `Left Shift` |
| Board the boat / interact when prompted | `E` |
| Pause / resume | `Esc` |

The main menu and settings can be operated with the mouse.

## Download and Play on Windows

The standalone prototype is packaged as:

**`TheLightkeepers-v0.1.0-Windows-x64.zip`**

1. Download the ZIP from this project's **GitHub Releases** section when the release is published.
2. Extract the entire archive.
3. Open the `TheLightkeepers-v0.1.0-Windows-x64` folder.
4. Run **`The Lightkeepers.exe`**.

Keep the executable, its `_Data` folder, `UnityPlayer.dll`, and the other bundled runtime files together. **Unity Editor is not required to play** the Windows x64 build.

## Built With

- **Unity 6** — editor version `6000.0.58f1`
- **C#** — gameplay systems, scene transitions, collectibles, boats, ghosts, and UI logic
- **Universal Render Pipeline (URP)** — lighting and rendering
- **Unity UI Toolkit** — main menu, loading screen, in-game HUD, and pause/settings interfaces
- **Unity Input System and Starter Assets (Third Person)** — player controls
- **Cinemachine** — third-person camera support
- **Unity Audio** — ambient audio, music, and gameplay sound effects

### Open the Unity Project

For development, use **Unity Hub** and the **Unity 6 editor version `6000.0.58f1`**.

1. Obtain the Unity project with the assets you are licensed to use.
2. In Unity Hub, choose **Add project from disk** and select the folder containing `Assets`, `Packages`, and `ProjectSettings`.
3. Allow Unity to import the files and resolve packages.
4. Open `Assets/Scenes/Splash.unity` to follow the normal startup flow, or open one of the playable level scenes directly in the Editor.

The Windows build can also be made through **File → Build Profiles → Windows (x64)**, using the enabled scene list already configured in the project.

### Project Structure

```text
TheLightkeepers-GitHub/
├── Assets/
│   ├── Audio/                # Audio content
│   ├── Scenes/               # Splash, menus, levels, loading, and ending
│   ├── Scripts/              # Gameplay and interface logic
│   ├── UI/                   # UI Toolkit assets
│   └── ...                   # Environment, character, and effects assets
├── Packages/                # Unity package manifest and lock file
├── ProjectSettings/         # Unity project configuration
├── docs/
│   └── images/              # Gameplay and development screenshots
├── .gitignore
├── LICENSE
├── THIRD_PARTY_NOTICES.md
└── README.md
```

Unity `.meta` files are kept with their assets to preserve project references. Generated folders such as `Library`, `Temp`, and `Logs` are excluded from the source copy.

## What's Next?

**v0.1.0 covers the first two islands.** The following additions are planned for future updates:

- More islands inspired by the natural elements and the world's lost balance
- New environmental puzzles and platforming challenges
- Additional hazards, encounters, and progression mechanics
- A continuation of the Lightkeeper's story beyond the snowy village

## License and Credits

Designed and developed by **[fatemehschavoshi](https://github.com/fatemehschavoshi)**, with **CHAVOSH** branding in the game.

Original code and documentation written for this project are made available under the **[MIT License](LICENSE)**. This license does not cover imported Unity Asset Store packages, third-party code, models, textures, fonts, sound recordings, or other third-party content. See **[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)** for the asset credits and separate license terms.

The Windows build is distributed as a playable game. A public source repository must not include raw third-party assets unless their licenses allow that form of redistribution.

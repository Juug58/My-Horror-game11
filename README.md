[README_horror_en.md](https://github.com/user-attachments/files/36429296/README_horror_en.md)
# 🎮 Code of Darkness

> A first-person survival horror game built with Unity: explore the wilderness, search abandoned houses, crack locker passwords, and survive while an AI-controlled monster hunts you down.

---

## 📖 About

**Code of Darkness** is a survival horror game. You find yourself in an abandoned area with several houses. To escape, you need to find keys hidden inside locked, password-protected lockers. But you are not alone: a monster roams the area, listening for you, searching, and chasing you down.

## ✨ Features

- 👹 **AI-controlled monster**: patrols the area, reacts to the player, and chases them
- 😱 **Jumpscares**: sudden frightening events at key moments
- 🌲 **Open terrain**: a large area to explore
- 🏚️ **Houses to search**: each one hides items and clues
- 🔐 **Password-locked lockers**: keys are protected by a code you have to figure out
- 🔑 **Key hunt**: the main goal of the game

## 🕹️ Gameplay

1. Explore the area and enter the houses.
2. Look for clues, notes, and items that help you discover the password.
3. Open the locker with the code lock and take the key.
4. Avoid the monster: hide, stay quiet, and don't get caught.
5. Collect all the keys and escape.

## 🎛️ Controls

> ⚠️ Check and adjust to match your game.

| Action | Key |
|---|---|
| Move | `W` `A` `S` `D` |
| Look | Mouse |
| Sprint | `Shift` |
| Interact | `E` |
| Flashlight | `F` |
| Pause / menu | `Esc` |

## 🛠️ Tech Stack

- **Engine:** Unity `2022.3 LTS`
- **Language:** C#
- **Monster AI:** `[NavMesh / state machine / other]`
- **Render pipeline:** `[Built-in / URP / HDRP]`

## 🚀 Getting Started

### Requirements

- [Unity Hub](https://unity.com/download)
- Unity version `2022.3 LTS`
- Git (optionally Git LFS if the repository contains large files)

### Installation

```bash
# 1. Clone the repository
git clone https://github.com/Juug58/[repository].git

# 2. Open Unity Hub → Add → select the project folder
# 3. Wait for the assets to import
# 4. Open the scene Assets/Scenes/[MainScene].unity
# 5. Press Play ▶
```

## 📁 Project Structure

```
Assets/
├── Scenes/        # Game scenes
├── Scripts/       # C# scripts (AI, player, lockers, jumpscares)
├── Prefabs/       # Prefabs (monster, houses, lockers)
├── Models/        # 3D models
├── Materials/     # Materials and textures
├── Audio/         # Sounds and music
└── UI/            # User interface
```

> Adjust the structure to match the real one.

## 🗺️ Roadmap

- [x] Come up with a game title
- [ ] Add more houses and keys
- [ ] Improve the monster AI
- [ ] Add new jumpscares and sounds
- [ ] Menu, settings, saves
- [ ] Windows build

## 🤝 Contributing

Found a bug or have an idea? Open an [Issue](../../issues) or submit a Pull Request.

## 📜 License

`[Specify a license, e.g. MIT]`. Third-party assets belong to their respective authors.

## 👤 Author

**Juug58** — [GitHub](https://github.com/Juug58)

---

⭐ If you like the project, give it a star!

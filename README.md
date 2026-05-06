# ShotGun 🔫

A turn-based shooting game built with **C# Windows Forms (.NET 8)**, where you face off against a computer opponent in a tactical reload-and-shoot duel.

---

## 🎮 Gameplay

Each round, both the player and the computer simultaneously choose one of four moves. The outcome depends on the combination of moves chosen.

### Moves

| Move | Description |
|------|-------------|
| **Load** | Adds 1 bullet to your chamber |
| **Shoot** | Fires 1 bullet at your opponent (requires at least 1 bullet) |
| **Block** | Deflects an incoming shot |
| **Shotgun** | Fires all bullets at once — instant win! (requires at least 3 bullets) |

### Outcome Table

| Player → / Computer ↓ | Shoot | Load | Block |
|---|---|---|---|
| **Shoot** | Both lose a bullet | Player wins! | Player loses a bullet |
| **Load** | Computer wins! | Both gain a bullet | Player gains a bullet |
| **Block** | Computer loses a bullet | Computer gains a bullet | Nothing happens |

---

## 🏗️ Project Structure

```
ShotGun/
├── ShotGun.sln
└── ShotGun/
    ├── ShotGun.csproj
    ├── Program.cs          # Entry point
    ├── Form1.cs            # UI logic and event handlers
    ├── Form1.Designer.cs   # Auto-generated form layout
    ├── Form1.resx          # Form resources
    └── Classes/
        ├── Player.cs       # Player state and actions
        ├── Computer.cs     # Computer state, actions and random move logic
        └── Game.cs         # Game rules and winner logic
```

---

## 🚀 Getting Started

### Requirements
- Windows OS
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or later
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)

### Running the Project

1. Extract the ZIP and open `ShotGun.sln` in Visual Studio
2. Press **F5** or click **Start** to build and run
3. The game window will launch — start playing!

---

## 🧱 Class Overview

### `Player.cs`
Manages the player's bullet count with methods to `Load`, `Shoot`, check `PlayerCanShoot()`, and `PlayerCanUseShotgun()`.

### `Computer.cs`
Same as Player but also includes `ComputerGetMove()` which randomly selects from `Shoot`, `Load`, or `Block` each turn.

### `Game.cs`
Contains the core `Winner(playerMove, computerMove)` method that evaluates both moves and returns the round result. Also handles `Reset()`.

### `Form1.cs`
Handles all button click events (`Shoot`, `Load`, `Block`, `Shotgun`, `Restart`) and updates the UI labels to reflect current game state.

---

## 📸 UI Overview

- **Player Shots** — displays your current bullet count
- **Computer Shots** — displays the computer's current bullet count
- **Status** — shows the result of the last round
- **Shoot / Load / Block / Shotgun** — action buttons (Shoot and Shotgun are disabled when you don't have enough bullets)
- **Restart Game** — resets both players back to 0 bullets

---

## 📄 License

This project was created as a school assignment. Free to use and modify for educational purposes.

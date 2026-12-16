# FPS Limiter (Pathfinder: Wrath of the Righteous)

Control your game's frame rate through a simple in-game configuration slider.

(Mod need Unity Mod Manager)

## Features

- **Custom FPS Limit:** Set your target frame rate from 30 to 240 FPS.
- **Default Limit:** Starts at 72 FPS.
- **VSync Control:** Automatically disables VSync to allow the FPS limiter to work.

## Configuration

1. Launch the game.
2. Open the Unity Mod Manager interface using `Ctrl + F10`.
3. Find FPS Limiter in the mod list.
4. Adjust the FPS Limit slider to your preferred value (30–240 FPS).

## Installation

1. Download the latest `FpsLimiter.zip` from the [Releases](../../releases) page.
2. Open Unity Mod Manager.
3. Navigate to the **Mods** tab.
4. Drag and drop `FpsLimiter.zip` into the Mods tab.
5. Launch the game.

## Building from Source

### Requirements

- .NET SDK.
- Pathfinder: Wrath of the Righteous installed.

### Build

Run the following command from the project directory:

```bash
dotnet build -c Release -p:Managed="\Wrath_Data\Managed"
```

The compiled DLL will be generated at:

```text
bin/Release/net48/FpsLimiter.dll
```

## Project Structure

```text
FpsLimiter-WotR/
├── Main.cs
├── FpsLimiter.csproj
├── Info.json
├── README.md
├── LICENSE
└── .gitignore
```

## Releases

Download the latest version from the [GitHub Releases](../../releases) page.

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.

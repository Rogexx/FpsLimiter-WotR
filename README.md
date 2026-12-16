# FPS Limiter (Pathfinder: Wrath of the Righteous)

Fps limiter mod for Pathfinder: Wrath of the Righteous

## Install
Download the zip from Releases (or Nexus Mods) and drag it into Unity Mod Manager's Mods tab.
Press Ctrl+F10 in-game to adjust the limit.

## Build
Requires the .NET SDK and the game installed.
    dotnet build -c Release -p:Managed="<game folder>\Wrath_Data\Managed"
Output: bin/Release/net48/FpsLimiter.dll

## License
MIT

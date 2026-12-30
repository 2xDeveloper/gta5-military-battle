# GTA 5 Military Battle

[![build](https://github.com/2xDeveloper/gta5-military-battle/actions/workflows/build.yml/badge.svg)](https://github.com/2xDeveloper/gta5-military-battle/actions/workflows/build.yml)

A single player mod for GTA V on PC. The player and four computer-controlled teammates hold an arena against waves of enemy soldiers that get bigger every time.

![The four built-in arenas](docs/arenas.png)

The four built-in arenas, drawn from the coordinates in the code.

## What it does

- Opens a small menu with number keys: team, arena and round length (5 minutes, 10 minutes or unlimited).
- Shows the chosen arena on the game map before the battle starts.
- Sends 30 enemies in the first wave and 10 more in every wave after that.
- Puts two to four military vehicles and 8 to 12 barriers and ammo boxes at random spots.
- Moves soldiers of both sides back when they leave the arena.
- Ends when the player dies, when the time is up or from the menu, and removes the soldiers, vehicles and barriers.
- Loads more arenas from XML files.

The team only changes how the teammates look.

## How it works

ScriptHookVDotNet loads the mod and calls it once per frame. [`src/MilitaryBattleMod.cs`](src/MilitaryBattleMod.cs) passes each frame either to the menu or to the running battle.

- [`src/Battle.cs`](src/Battle.cs) runs a round. A wave counts as beaten when no enemy is alive, but not in the first 2.5 seconds after spawning, because soldiers can die while they spawn. Without that pause the waves would start one after the other.
- The same file hands dead soldiers back to the game. The game can only hold a limited number of characters, and the bodies of old waves would use them up.
- Nobody is told whom to shoot. Both sides are put into relationship groups that hate each other, and the game does the rest.
- [`src/SetupMenu.cs`](src/SetupMenu.cs) draws the menu as a subtitle, which can hold 99 characters. That is why arenas are shown four per page. Keys are read every frame, so each press starts a short pause.
- [`src/BattleLocationLoader.cs`](src/BattleLocationLoader.cs) reads custom arenas. ScriptHookVDotNet runs a copy of the DLL from a cache folder, so the loader looks up the original file to find the folder next to it.

## Run it

You need GTA V on PC, [Script Hook V](http://www.dev-c.com/gtav/scripthookv/), [ScriptHookVDotNet 3](https://github.com/scripthookvdotnet/scripthookvdotnet/releases) (it includes the version 2 API that this mod uses) and the .NET SDK.

1. Build the mod:

   ```
   dotnet build -c Release
   ```

2. Copy `bin/MilitaryBattle.dll` into the `scripts` folder of the game. Create the folder if it is missing.
3. Optional: copy the `Locations` folder into `scripts` and change [`ExampleMap.xml`](Locations/ExampleMap.xml). Every XML file becomes one more arena.
4. Start story mode. The menu opens by itself after a few seconds.

| Key | Action |
| --- | --- |
| F10 | Open or close the menu |
| 1 to 4 | Choose |
| 9 and 0 | Next and previous arena page |
| Escape or Backspace | Close the menu |

Only for single player. This project has no connection to Rockstar Games.

## Built with

C#, .NET Framework 4.8, ScriptHookVDotNet.

## Status

Prototype, February 2026. The code builds, and the menu and the wave rules were tested outside the game with a stand-in for the game API. This version has not been played in the game yet.

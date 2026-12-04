# JEUX_LABYRINTHE: 2D maze shooter (C# / OpenGL)

A 2D top-down maze game built in C# on an OpenGL engine. The player walks through a maze, collects coins
and fights enemies that detect them and shoot back.

> School project carried out as part of the BTS SIO curriculum. The original repository is hosted on Azure DevOps; this is a public mirror.

## Features
- Maze interface with frame-based movement (smooth motion) and collision handling
- Random spawn on one of the 3 paths of the maze at launch
- Animated player sprite (horizontal mirroring + animation states driven by booleans)
- 15 enemies placed at random positions
- Player shooting; enemies can be eliminated
- Enemy AI: enemies turn around when the player is behind them within a certain range, and shoot every 0.5 s
- If the player is hit, they respawn at the starting point
- 20 animated coins to collect; once all are collected, coins and enemies respawn at new positions

## Tech stack
- C# / .NET 10, console host + OpenGL rendering
- `JLV.LibGraph.Core` (school graphics library)
- Textures loaded from the `TEXTURES/` folder

## My contribution
The OpenGL engine (`MOTEUR/MOTEUR_OPENGL.cs`, `MOTEUR/OUTILS.cs`, `MOTEUR/Program.cs`) was provided by our teacher as a starting framework. All of the game logic is my own work, written in `MON_ANIMATION.cs`.

## Getting started
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (17.14+) or later, with the *.NET desktop development* workload (to open the `.slnx` solution)

```bash
git clone https://github.com/dertrix989/JEUX_LABYRINTHE.git
cd JEUX_LABYRINTHE
dotnet run --project JEUX_LABYRINTHE
```

**Author:** Maoris Fernandez, BTS SIO student (SLAM option, software development), Lycée CCI du Gard, Nîmes, France.

# test-game

A 3D obstacle-dodging game in Unity, built by following the Brackeys Unity beginner tutorial and then extended with my own additions.

## What I added beyond the tutorial

- **Color-changing obstacles**
- **A different skybox**
- **Moving obstacles** that slide back and forth using linear interpolation (lerp)

## What's in it

- 3 levels (`leve01`, `level02`, `level03`) with a level-complete screen between them
- Score based on how far you get
- Player movement with physics, a following camera, and a restart when you hit an obstacle

## Scripts

| Script | What it does |
| --- | --- |
| `movement.cs` | Moves the player forward and left/right |
| `followplayer.cs` | Keeps the camera behind the player |
| `playercollide.cs` | Ends the run when the player hits an obstacle |
| `movingobstacle.cs`, `lerp script.cs` | Move obstacles back and forth |
| `score.cs` | Shows the score |
| `GameManager.cs`, `completelevel.cs`, `endtrigger.cs` | Game over, restart and loading the next level |

## Run it

Open the folder in Unity Hub, open `Assets/leve01.unity`, and press Play.

Credit: based on [Brackeys' "How to make a Video Game" Unity series](https://www.youtube.com/user/Brackeys).

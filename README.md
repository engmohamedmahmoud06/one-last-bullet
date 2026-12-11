# One Last Bullet

A small 2D shooter written in C# with Windows Forms on .NET 8. You stand at the bottom of the screen, zombies fall from the top, and you shoot them before they reach you. No engine and no game framework: the whole game is one form, one timer, and four small classes.

## Controls

| Key | Action |
| --- | --- |
| Left / Right arrows | Move the player |
| Space | Fire one bullet (one per press) |
| Enter | Start a game, or restart after game over |
| P | Pause and resume |

## How to run

Needs Windows and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

Clone this repo, then from the folder that holds the `.sln`:

```
dotnet run --project OneLastBullet.csproj
```

Or open `One Last Bullet.sln` in Visual Studio 2022 and press F5.

The project targets `net8.0-windows` and uses WinForms, so it runs on Windows only.

## How it plays

- You start with 3 lives and 15 bullets. Zombies spawn at the top and fall; one that reaches the bottom or touches you costs a life.
- Every 10 kills a heart drops and gives back one life.
- When your ammo drops to 3 or less, an ammo box falls; catching it gives 10 bullets.
- Zombies get faster every 10 kills, so the longer you last the harder it gets.
- Game over at 0 lives, and your kill count stays on screen the whole time.

## How it is built

- `Form1.cs` holds the game loop: a 20 ms `Timer` moves everything, checks collisions and redraws the screen, with `DoubleBuffered` on to stop flicker.
- `GameObject.cs` is the base class for anything on screen: position, size, speed, a `Bounds` rectangle used for collisions, and virtual `Move` and `Draw` methods. Zombies and ammo boxes use it directly.
- `Player.cs`, `Bullet.cs` and `Heart.cs` inherit from `GameObject` and override only what differs: the player moves left and right, bullets move up instead of down, and the heart draws itself as a red heart instead of a sprite.
- Collisions are rectangle intersection tests (`Rectangle.IntersectsWith`) between the player, the bullets and the falling objects.
- Sprites are PNG files at the repo root, copied into a `Resources/` folder next to the executable at build time and loaded from `AppContext.BaseDirectory`.

## Project structure

```
One Last Bullet.sln
OneLastBullet.csproj
Program.cs            entry point
Form1.cs              game loop, input, spawning, collisions
Form1.Designer.cs     form and timer setup
GameObject.cs         base class
Player.cs             player movement
Bullet.cs             projectile
Heart.cs              extra-life pickup
*.png                 sprites, copied into Resources/ next to the exe at build time
```

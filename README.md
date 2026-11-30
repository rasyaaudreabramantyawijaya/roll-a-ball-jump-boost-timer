# Roll-a-Ball — Jump, Speed Boost & Timer

3D **Roll-a-Ball** game built in **Unity 6 (`6000.3.27f1`, Universal Render Pipeline)** based on the [Unity Learn Roll-a-Ball](https://learn.unity.com/course/roll-a-ball) project, extended with custom gameplay mechanics.

## Base Roll-a-Ball Features
- Physics-driven player sphere (`Rigidbody` + Unity Input System)
- Smooth offset follow camera (`CameraController`)
- Enclosed 3D arena with boundary walls and interior obstacles
- 12 rotating collectible cubes (`PickUp` prefab + `Rotator`)
- Score counter and win/end-game UI using TextMeshPro

## Custom Modifications
1. **Jump (`Space`) & Elevated Obstacles:** Grounded jump mechanic (`ForceMode.Impulse`) paired with four jumpable hurdles and a raised central platform holding elevated collectibles.
2. **Speed Boost Pads:** Four glowing cyan pads around the arena (`SpeedBoostPad`) that grant a temporary speed multiplier, forward impulse, pad pulse feedback, and an active boost HUD indicator.
3. **Countdown Timer & Instant Restart (`R` / UI Button):** A 45-second countdown timer with color warnings under 10 seconds, clear **You Win!** / **Time's Up!** states, and instant restart via `R` or the on-screen **Restart** button.

## Controls

| Input | Action |
|---|---|
| `W A S D` / `Arrow Keys` | Move the ball |
| `Space` | Jump (when grounded) |
| Roll onto Cyan Pads | Activate temporary Speed Boost |
| `R` or **Restart** button | Restart the current round |

## How to Open & Play
1. Open **Unity Hub** and click **Add -> Add project from disk**.
2. Select this repository folder and open it with **Unity `6000.3.27f1`** (or a compatible Unity 6 Editor).
3. Open scene `Assets/Scenes/MiniGame.unity`.
4. Press **Play**.

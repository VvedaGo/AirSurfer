# AirSurfer

A three-course Unity runner. Collect boards and hold the play area to surf. Drag up
or down to change altitude, and release to fall under gravity. One pickup adds
three boards; flying spends them at a fixed cadence. Touch and mouse use the
same pointer controls.

## Run locally

1. Open this repository root in Unity **2021.3.1f1**.
2. Open `Assets/Scenes/Level0.unity` and enter Play Mode.
3. Play all three courses in Build Settings order. Next on Level2 returns to Level0.

## Checks before merging

- Move normally and collect a board. The HUD increases by three; double contact
  and dropped boards should not grant fuel.
- Hold on the play area to start using boards immediately. Drag vertically;
  a second touch must not steal the gesture. Releasing (or losing app focus)
  restores gravity. Holding until empty must also end flight.
- Touch a barrier or fall off the course. Only the loss panel should open,
  the player should stop, and Restart should reset boards and progress.
- Reach the finish. The progress indicator fills, only the win panel opens,
  and Next loads the following course. Test a complete Level2-to-Level0 wrap.
- Use **Window → General → Test Runner → EditMode** to run the flight cadence
  and course progress tests.

The legacy tracked APK and Unity-generated files are not updated by this
refactor. Build a new player from the project if you need a current APK.

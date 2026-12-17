<p align="center">
  <img src="docs/cover.jpg" alt="Sky Flip Stack – hypercasual stacking game made in Unity" width="100%">
</p>

<h1 align="center">Sky Flip Stack</h1>
<p align="center"><b>A hypercasual stacking game for mobile, made in Unity and C#</b></p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.1-000000?logo=unity&logoColor=white" alt="Unity 6">
  <img src="https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white" alt="C#">
  <img src="https://img.shields.io/badge/Platform-Android-3DDC84?logo=android&logoColor=white" alt="Android">
  <img src="https://img.shields.io/badge/Genre-Hypercasual-FF5A5F" alt="Hypercasual">
</p>

---

## About the game

A platform slides back and forth above the tower. Tap at the right moment to drop it. The part that hangs over the edge is cut off and falls, so the next platform gets smaller. Build the tallest tower you can.

## Features

- **One-tap gameplay** – tap anywhere to drop the moving platform
- **Real cutting** – the overhanging piece is sliced off and falls with physics
- **Perfect drops** – land exactly on the tower to keep the full size, get +2 points and build a perfect streak
- **Rising difficulty** – the platform moves a little faster as the tower grows
- **Two directions** – platforms take turns moving on the X and Z axis
- **High score** – best score is saved on the device
- **Polish** – colour-changing platforms, a bounce on each drop, a sky that changes colour over time, sounds, and a game over camera that zooms out to show the whole tower

## Code overview

| Script | What it does |
|---|---|
| `GameManager.cs` | Platform movement, overlap check, cutting, scoring, perfect streak, high score and game over |
| `CameraController.cs` | Camera that moves up with the tower and resets on restart |
| `SkyBackground.cs` | Sky colour gradient that changes over time |

## Built with

- Unity 6 (6000.1.3f1)
- C#
- TextMeshPro

## How to run

1. Clone the repository
   ```bash
   git clone https://github.com/iamakbarJahangir/Sky-Flip-Stack.git
   ```
2. Open the folder in **Unity Hub** with Unity **6000.1.3f1** or newer.
3. Open `Assets/Scenes/Game.unity` and press **Play**.
4. To build for Android: **File → Build Profiles → Android → Build**.

## Author

**Akbar Jahangir** – Unity Mobile Game Developer
[LinkedIn](https://www.linkedin.com/in/akbarjahangir) · [YouTube](https://www.youtube.com/@akbarjahangirdev) · [Portfolio](https://claude.ai/artifact/E46KJeiCwfFj1VmHad8PPD) · jahangirakbar015@gmail.com

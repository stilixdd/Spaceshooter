# SpaceShooter (Unity WebGL)

Arcade **space shooter** made with **Unity** and published as a **WebGL (HTML5)** game.
You control a spaceship and destroy incoming meteorites with lasers to earn points. Avoid collisions — you only have **3 lives**.

## Play Online
https://stilixdd.itch.io/spaceshooter

## Gameplay
- **Shoot meteorites** with lasers to gain score
- **Enemy spawning:** meteorites spawn continuously over time
- **Lives system:** player starts with **3 lives**; colliding with a meteorite costs 1 life
- **Win condition:** reach a target score → **Win Screen**
- **Lose condition:** 0 lives → **Lose Screen**

## Screens / Game Flow
- **Start Screen**
- **Gameplay**
- **Win Screen** (after reaching the target score)
- **Lose Screen** (when lives reach 0)

## Visuals
- Starfield background
- Additional spaceship movement for a more natural/realistic feel

## Tech
- Unity (WebGL / HTML5 export)
- C#

## Controls
- Move: WASD
- Shoot: Space
- Start: Enter
- Quit/Pause: Esc

## Local Setup (optional)
1. Clone the repository
2. Open the project in **Unity Hub**
3. Press **Play** in the editor

## Future Improvements (optional)
- Object pooling for meteorites/lasers
- Difficulty scaling (spawn rate over time)
- Highscore saving
- Sound effects and music

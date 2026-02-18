# Midterm Project Proposal

**Name: Jinlan Zhao**

**Course: MTEC-340**

## Game Title: Not decided yet)
*(Inspired by Flappy Bird)*

## Game Overview

For my midterm project, I plan to develop a 2D arcade-style game inspired by *Flappy Bird*. The core mechanic centers on a single-input control system in which the player presses a key to make the bird flap upward against constant gravity while navigating through an endless sequence of obstacles. The objective is to survive as long as possible and achieve the highest score.

My implementation will recreate the fundamental physics-driven gameplay using Unity’s 2D system, including Rigidbody-based movement, procedural obstacle spawning, collision detection, and score tracking. Beyond replicating the original structure, I intend to expand the gameplay by introducing collectible items and hazard elements that alter scoring and temporarily affect the player’s state. These additions aim to create a stronger sense of risk and reward while preserving the simplicity of the one-button control design.

## Good Outcome Deliverable

At minimum, I will implement a fully playable version of the game that includes physics-based bird movement, continuously spawning pipe obstacles, collision detection with pipes and ground, a functional scoring system, a clear game-over state, and the ability to restart the game. The game will also include a basic user interface displaying the current score and a visual indication when the game ends.

## Better Outcome Deliverable

If development proceeds smoothly, I expect to refine the experience by introducing progressive difficulty. This may include gradually increasing obstacle speed or adjusting gap sizes over time to maintain challenge. I also plan to incorporate scrolling background elements for improved visual polish, and a cleaner internal game-state structure to manage transitions between start, play, and game-over states. 

## Best Outcome Deliverable

For the most ambitious version of the project, I plan to introduce two additional gameplay systems: collectible gift boxes and bomb hazards.

Gift boxes will appear intermittently along the bird’s flight path. Collecting them will grant bonus points, encouraging players to take calculated risks by deviating slightly from the safest trajectory through pipe gaps.

Bombs will function as negative hazards. If the bird collides with a bomb, the player will lose points rather than immediately ending the game. In addition, the bird will temporarily change appearance. For example, turning black for five seconds to visually indicate a penalty state. During this period, I may introduce a subtle gameplay modification, such as slightly reduced flap strength or temporary visual distortion, depending on development feasibility. After the timer expires, the bird will return to its normal state.

## Next Steps and Required Skills

My immediate next steps include setting up the Unity 2D project environment, building the bird prefab with Rigidbody2D physics, implementing the flap mechanic, and constructing a procedural pipe spawning system. After establishing a stable core gameplay loop, I will integrate score tracking and structured game-state management.

To complete this project successfully, I will refine my understanding of 2D physics tuning, collision handling with triggers, timed status effects using Coroutines, and modular game architecture. I may also research procedural spawning systems and object management strategies to maintain performance efficiency.

---

# One-Page Game Design Primer  

## High Concept

*Flappy Bird* is a physics-driven, single-input arcade game that challenges players to navigate an endless series of obstacles while balancing risk and reward through optional collectibles and penalty-based hazards.

## Genre

Arcade / Endless Reflex Game

## Target Platform

Primary: Desktop (Keyboard Input)  
Potential Extension: Mobile Touch Input

## Core Gameplay Loop

The player presses a single key to flap upward while gravity continuously pulls the bird downward. Pipes move horizontally across the screen, creating vertical gaps that must be navigated with precise timing. Each successful pass increases the score. Colliding with pipes or the ground ends the game. Optional collectible gift boxes increase score, while bomb hazards reduce score and trigger a temporary penalty state.

## Core Mechanics

The game is built around three interacting systems: physics-based vertical movement, procedural obstacle spawning, and dynamic scoring. The addition of collectibles and hazards introduces strategic decision-making within an otherwise minimal control structure. The design emphasizes clarity, fairness, and fast restart cycles to encourage repeated play attempts.

## Player Experience Goals

The intended player experience includes tension from narrow obstacle gaps, satisfaction from precise control timing, and heightened engagement through optional risk-taking. The temporary penalty effect after bomb collision is designed to create short-term pressure without immediately ending the session, thereby increasing emotional variability within each run.


## Risk Assessment

From a development perspective, the primary risks of this project lie in physics tuning, game-state management, and feature scope control. Although the core mechanic appears simple, achieving responsive and consistent `Rigidbody2D` behavior requires careful adjustment of gravity and flap force to ensure the game feels fair rather than frustrating. Additionally, managing clean transitions between Start, Playing, GameOver, and temporary penalty states (such as the bomb effect) introduces structural complexity that can lead to unintended bugs if not centralized properly in a GameManager system. Procedural spawning of pipes, gift boxes, and bombs also presents fairness risks, as poorly constrained randomization may create unavoidable situations. Finally, there is a significant risk of scope expansion; adding collectibles, timed visual effects, and difficulty scaling increases system interdependence, so maintaining a stable core gameplay loop before implementing advanced features will be essential to ensure a polished final submission.


<div align="center">

#  Electronics Vs Clankers 

<!-- Replace with a banner or gameplay GIF -->
<img src="Assets/Images/logo.png" alt="Electronics Vs Clankers banner" width="400"/>


</div>

---

## The Story

AI robots, the **Clankers**, have found a lake in Antarctica and they're coming to drain it for there data centers. The only thing standing in their way is your pile of household electronics.

Build your defense, survive wave after wave, and see how high you can push your score before the lake runs out.

##  How to Play

1. **Pick a unit card** from the bar at the bottom of the screen with your mouse or pressing numpad 1 til 3.
2. **Click** on a tile to place the unit. Units can't be placed on the enemy path.
3. **Spending energy.** Every unit costs energy, and your Power Generators keep it flowing.
4. **Survive.** Every clanker that reaches the lake drains more of the lakes health. At zero, it's game over for you!.

There is no final wave. It's endless, so it's just you against the score.

##  Electronics

| | Unit | What it does |
| :-: | --- | --- |
| <img src="Assets/Images/nailgun.png" alt="Electronics Vs Clankers banner" width="300"/> | **Nail Gun** | Fires and Targets nails at a single enemy |
| <img src="Assets/Images/WhatsApp Image 2026-11-26 at 13.04.25.jpeg" alt="Electronics Vs Clankers banner" width="300"/> | **Fridge** | Fires ice cubes at a single enemy on one direction |
| <img src="Assets/Images/Unit1.png" alt="Electronics Vs Clankers banner" width="300"/> | **Power Generator** | Generates energy over time |


##  The Clankers
<p align="center"> <img src="Assets/Images/Game Over.jpg" alt="Electronics Vs Clankers banner" width="500"> </p>
Robots march along the path toward the lake. With every wave they get **tougher, faster and grew in numbers**.

##  Features

-  Endless wave survival with increassing difficulty
-  Energy economy: generate it from the genrator, spend it
-  Score tracking for every kill
-  Particle effects on hits and kills
-  Clean HUD: energy top-left, score top-right, unit cards at the bottom

##  Screenshots

<!-- Add screenshots to /docs and update the paths -->
| Title Screen | Gameplay | 
| :-: | :-: |
| ![gameplay](Assets/Images/TitlescreenScreenshot.png) | ![cards](Assets/Images/GameplayScreenshot.png) |

##  Play the Game

**[Download the latest build from Releases](../../releases)**

Unzip it and run the executable.

## Roadmap

- [ ] More tower types
- [ ] More enemy types
- [ ] Multiple maps with different paths
- [ ] Saved high scores

##  Team

| Name | Role |
| --- | --- |
| **Hussein Taha** | UI, SFX, music, energy system, wave system, enemy logic |
| **Miguel Antunes** | Title and gameover screen art,Fridge Unit |
| **Duarte Fidalgo** | Effects for enemy and units,Improvments for the enemy logic,NailGun Unit,Improvments for the wavesystem,improvments for when placing a unit |

##  Credits

Built with help from these tutorials and their open-source repos:

- [Brackeys: Tower Defense Tutorial](https://github.com/Brackeys/Tower-Defense-Tutorial) ([playlist](https://www.youtube.com/playlist?list=PLPV2KyIb3jR4u5jX8za5iU1cqnQPmbzG0))
- [Antarsoft: 2D Tower Defense Game Tutorial](https://github.com/Antarsoft/2D-Tower-Defense-Game-Tutorial) ([playlist](https://www.youtube.com/playlist?list=PLjAb99vXJuCS-7qX9i-ypXgnn-iGDlpCf))

##  Systems and Tools

below is all the unity systems and tools we used so far for this project


UI Toolkit / UI Builder (Game UI.uxml): used for the HUD: power at the top left, score at the top right, and unit cards selection along the bottom bar. 



Waypoint system: enemies move along a series of waypoints to follow the path. We used waypoints because they are simple to implement and the path can be edited directly in the scene by moving or adding points, without changing any code. 




Wave spawner:The wave spawner creates enemies in waves. After each wave it increases the number of enemies, their health and their speed, so the game gets steadily harder. This scaling is what makes the game endless, since there is no final wave. 




Energy system: This system tracks the player's power. Power Generators produce it at a set interval, and the player spends it to place units. Placing a unit is only allowed if the player has enough power. 




Score system The score increases each time an enemy is killed, and the HUD label is updated immediately. Because the game has no win condition, the score is the player's measure of success. 



Prefabs: Every tower, enemy  is a prefab. This lets the game spawn them at runtime and lets us change a prefab once to update every copy.




Layers and layer masks : Layers separate the enemy path from the valid placement area. When the player clicks, a layer mask check makes sure units can only be placed on valid tiles and never on the path. 




Colliders and triggers: Colliders and triggers detect when a projectile hits an enemy, when towers detect enemies in range, and when an enemy reaches the end of the path and damages the water.




Animator: The Animator controls the animations of the enemies, such as the movement and attack animations.




Audio: Sound effects (such as placing units and shooting) and background music make the game feel more responsive and give the player feedback on their actions.




Particle System: Particle effects add visual feedback to actions such as hiting the enemy or killing them.


## Generative AI Disclosure

There were minor issues that need to be fixed by asking for help from Generative ai that would have noramly taken hours to figure out on our own due to some of them being niche bugs only other use of ai was the robots and they were harmed in the making of the game. 

---
<div align="center">

Made for the Game Frameworks mini-game project · Creative Technologies

</div>

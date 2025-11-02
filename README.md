# M1 - Applied Math in Games: Summative Assessment

A Unity 3D project inspired by **Racquetball**, showcasing the use of **physics**, **rigidbody dynamics**, and **scene management** to simulate a realistic bouncing ball game with scoring, lives, and game state transitions.

## 🎮 Features
- 🟢 **Main Menu** with Start and Quit options  
- 🔵 **Gameplay Scene** where the ball continuously moves and bounces using real Unity physics  
- 🔴 **Game Over Scene** that displays after all lives are lost  
- ⚙️ **Dynamic ball behavior** — direction and speed adjust with every bounce  
- 🧠 **Consistent physics** using Rigidbody and colliders (with bounce material)  
- 💥 **Color-changing ball** on every collision for visual feedback  
- 💯 **Score and Lives UI** tracked across gameplay  
- 🎨 **Custom game environment** (walls, paddle, and floor) designed in 3D space  

## 🕹️ Controls
| Action | Key |
|--------|-----|
| Move Paddle Up | **W** |
| Move Paddle Down | **S** |
| Quit Game | **ESC** *(via menu button in main menu)* |

## 🧱 Scene Flow
1. **Main Menu** — Displays background image and two buttons: **Start Game** and **Quit Game**  
2. **Game Scene** — Ball physics and paddle control; scoring and lives tracking  
3. **Game Over Scene** — Displays final score and a **Return to Menu** option  

## 🧩 Technical Highlights
- Uses **Unity Physics Materials** for realistic wall bounces  
- Maintains **constant velocity** to prevent ball slowdown  
- Implements **SceneManager** for transitions between scenes  
- Utilizes **PlayerPrefs** to save and display final score  
- All gameplay logic written in **C# scripts** (BallController, PaddleController, MainMenu)  

## 👨‍💻 Developer
**Alvaro Maldonado Zavala — EMC133L**



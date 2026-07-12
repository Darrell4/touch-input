# Mobile Input & Joystick System for Unity

<img width="1950" height="1300" alt="8a2c2e90-2591-40dc-a657-8749e4d88cf6" src="https://github.com/user-attachments/assets/6ce7d530-f3ef-409d-b144-2df6bd5b1e3f" />


A lightweight and flexible mobile control framework for Unity that provides reusable joystick systems, touch controls, customizable UI, and ready-to-use player controllers.

Designed for mobile game development, this system allows developers to quickly implement responsive touchscreen controls without building an input system from scratch.

---

## Features

## Joystick Systems

Includes multiple joystick styles commonly used in mobile games:

### Fixed Joystick

* Stays in a fixed screen position
* Ideal for FPS and action games

### Floating Joystick

* Appears where the player touches
* Provides a natural mobile control experience

### Dynamic Joystick

* Moves within a configurable area
* Flexible placement for different game styles

### 2D Joystick

Perfect for:

* Platformers
* Top-down games
* Puzzle games
* Arcade games

---

# Touch Controls

## Touch Field Camera Control

A dedicated touch input system for camera movement.

Supports:

* FPS camera look
* Third-person camera rotation
* Free-look systems
* Drag-based screen controls

---

# Mobile Buttons

Includes reusable mobile button components.

## Hold Button

Designed for continuous actions:

* Shooting
* Sprinting
* Attacking
* Charging abilities

---

# Included Controllers

## Mobile FPS Controller

Features:

* Joystick movement
* Touch camera control
* Jump functionality
* Smooth character movement

## Mobile Third-Person Controller

Features:

* Joystick movement
* Touch camera orbit
* Character rotation toward movement direction
* Jump functionality

---

# Customization

All controls are designed to be easily modified.

Customizable options:

* Joystick size
* Movement range
* UI sprites
* Input sensitivity
* Input scaling
* Camera sensitivity
* Movement speed

The system can be adapted to match different gameplay styles and UI designs.

---

# Technical Overview

The project uses a modular architecture:

## Input Layer

Handles:

* Joystick input
* Touch input
* Button states

## Controller Layer

Converts input data into player movement and actions.

## UI Layer

Provides customizable mobile controls while keeping gameplay systems separate.

This separation makes the system easier to expand and maintain.

---

# Technologies

* Unity
* C#
* Unity UI (UGUI)
* EventSystem-based input handling

---

# Platform Support

Supported platforms:

- Android
- iOS
- Unity Editor testing

---

# Compatibility

## Unity Version

Compatible with:

* Unity 2021.3 LTS and newer

## Render Pipelines

Supported:

- Built-in Render Pipeline
- Universal Render Pipeline (URP)
- High Definition Render Pipeline (HDRP)

---

# Use Cases

Suitable for:

* Mobile FPS games
* Third-person action games
* Adventure games
* Platformers
* Top-down games
* Arcade games
* Mobile prototypes

---

# Project Structure

```
MobileInputSystem
│
├── Scripts
│   ├── Joystick
│   ├── TouchControls
│   ├── Buttons
│   └── Controllers
│
├── Prefabs
│   └── MobileControls
│
├── Examples
│   ├── FPSController
│   └── ThirdPersonController
│
└── Documentation
```


# Author

Darrell Leitner

# Screenshots

<img width="2428" height="1352" alt="cf46052a-24ec-48a1-b75d-218b678136f5" src="https://github.com/user-attachments/assets/313a2ed2-7f5b-469e-9ecb-fe30a060fb54" />
<img width="3464" height="1948" alt="e99854eb-6151-466f-96c7-42fd304cf7a4" src="https://github.com/user-attachments/assets/7ae245d5-e576-43c8-9084-8da91b6b7e89" />
<img width="2388" height="1302" alt="7b8bbf83-f1d3-43bb-a989-2c812ee97cbf" src="https://github.com/user-attachments/assets/32755d5b-9bbc-4bda-9f5e-c975824f5dbc" />



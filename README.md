# 🐾 Virtual Reality Pets

**VR Mini-Project (Group E – VR - Pets - 08)**  
**Team:** Alena Cicek, Saharr Malakan, Laura Grozdanic

---

## Project Idea
We are developing an interactive VR application in **Unity** where users can interact and play with virtual pets. By keeping the asset architecture modular, different types of creatures (such as dogs, cats, or fantasy monsters) can be easily integrated.

The core experience focuses on natural interactions: calling the pet by its name, throwing toys for it to fetch, and giving simple voice commands.

---

## Core Features & Interactions
1. **Calling the Pet:** When the user calls the pet's name, it turns toward them and runs over.
2. **Fetching (Grabbing & Throwing):** Matching toys (e.g., a ball or stick for dogs, a ball of yarn for cats) can be grabbed and thrown. The pet chases after the toy, picks it up, and brings it back.
3. **Voice Commands:** Using speech recognition (e.g., Meta Voice SDK), the pet responds to spoken commands such as *"Sit"* (*"Sitz"*) and *"Down"* (*"Platz"*) by performing the corresponding animations.

---

## Hardware & Environment Concept (Quest 2 / Quest 3)
* **Software:** Unity (`6000.0.85f2`), Meta XR / Voice SDK
* **Hardware:** Meta Quest 2 with controllers / Meta Quest 3 with controllers for Mixed Reality / room-scan features

### Handling Real-World Environments & Collisions
To ensure virtual pets and objects behave believably and do not walk or fly through real walls, we plan a flexible/hybrid approach depending on the final target setup:
* **Option A – Quest 3 (Room Scan / Mixed Reality):** Using the Quest 3 room scan (Scene Mesh), a **NavMesh** is generated on the real floor surface so the pet only walks on accessible ground. Real walls and furniture receive colliders so thrown toys bounce off them physically.
* **Option B – Quest 2 (Virtual Environment, e.g., Park/Room):** The walkable area of the virtual scene is scaled to match the Guardian play space, with environment boundaries equipped with colliders for pet navigation (NavMesh) and toy physics.
* *(Both approaches can also be combined so the core mechanics work across both headsets.)*

---

## Project Requirements Overview

| Requirement | Planned Implementation |
| :--- | :--- |
| **Spatial Impression** | Stereoscopic rendering + motion parallax (6DoF) |
| **Navigation** | Teleportation and/or joystick locomotion |
| **Interaction** | Grabbing & throwing toys (controllers), voice commands |
| **Virtual Acoustics** | 3D spatial audio from the pet (barking, meowing, growling, footsteps) |
| **Animation** | State-based pet animations (walking, running, sitting, lying down, fetching) |
| **Physics & Collision** | Rigidbody physics for toys, collisions with floor, walls, and obstacles |

---

## Collaboration & Task Distribution
* **Version Control:** Shared GitHub repository (`VirtualReality_Pets`) configured with a Unity `.gitignore`. New features are developed on separate feature branches and merged into `main` via Pull Requests.
* **Team Coordination:** Regular in-person meetings at the university to test builds directly on the VR headsets.
* **Work Areas (see `PLAN.md`):**
  * **Pet Behavior & AI:** NavMesh navigation, state machine (Idle, Run, Fetch), and animations
  * **VR Interaction & Physics:** Grabbing/throwing mechanics, collider setup, and environment/room scaling
  * **Audio & Speech Recognition:** Meta Voice SDK integration (name call, *"Sit"*, *"Down"*) and 3D spatial audio

---

## License & Third-Party Assets

- **Project Code & Scenes:** Licensed under the [MIT License](LICENSE).
- **Third-Party SDKs & Assets:** Imported packages (such as the Meta XR All-in-One SDK) and any external 3D models, textures, or audio files remain subject to their respective original licenses and are excluded from the MIT License.

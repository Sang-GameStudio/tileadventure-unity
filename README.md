# tileadventure-unity
```python
readme_content = """# Tile Adventure 🍍🍓

[![Unity Version](https://img.shields.io/badge/Unity-6%20(6000.3.10f1)-blue.svg?style=flat-square)](https://unity.com/)
[![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20PC-orange.svg?style=flat-square)](https://unity.com/)
[![Architecture](https://img.shields.io/badge/Architecture-MVP%20Pattern-green.svg?style=flat-square)](https://en.wikipedia.org/wiki/Model%E2%80%93view%E2%80%93presenter)

A polished 2D puzzle match-3 tile adventure game built with Unity 6, showcasing advanced architectural patterns (MVP), modern asynchronous gameplay workflows, dynamic asset management, and a mathematically guaranteed solvable map generation algorithm.

---

## 🚀 Quick Start Guide

To run, play, and test the source code directly in your Unity Editor:

1. **Clone this repository** to your local machine:

```

```text
README.md file successfully generated.

```bash
   git clone [https://github.com/Sang-GameStudio/tileadventure-unity](https://github.com/Sang-GameStudio/tileadventure-unity)

```

2. Open **Unity Hub**, click **Add**, and select the cloned project folder.
3. Open the project using **Unity 6 (6000.3.10f1 LTS or compatible version)**.
4. In the **Project Window**, navigate to the scenes directory: `Assets > Scenes`.
5. Double-click to open **`HomeScene.unity`**. This is the root scene handling initial states, selection menus, and global background music managers.
6. Press the **Play** button at the top center of the Unity Editor to enjoy the game loop!

> 💡 *Note on first launch:* Because temporary caching dependencies (`Library` folder) are striped to ensure a lightweight repository, Unity will take 1-2 minutes to automatically reconstruct assets. Simply click **Clear** on the Console Window to wipe away initial graphics rendering warnings.

---

## ✨ Core Gameplay & Technical Features

* **Decoupled MVP Architecture:** Enforces strict Separation of Concerns using the **Model-View-Presenter** pattern combined with explicit C# Interfaces. Eliminates monolithic "Fat MonoBehaviours", maximizing code reusability and unit-testability.
* **Asynchronous Task Workflow (Async/Await):** Core matching mechanics, slot alignment, and sequential animation routines are entirely driven by modern C# Tasks. Utilizes thread-like structural locks (`_isProcessingMatch`, `_isInserting`) to completely eliminate item collision or click spamming race conditions.
* **Guaranteed Map Solvability:** Integrated with an automated triplet generation algorithm based on the Fisher-Yates Shuffle sequence. Maps calculate total available tiles and seed them in precise multiples of 3, guaranteeing zero deadlock states upon generation.
* **Dynamic Asset Loading via Addressables:** Tiles are loaded and initialized dynamically from memory profiles using **Unity Addressables Asset System** (`Addressables.InstantiateAsync`), decoupling physical scene files from heavy asset clusters.
* **Smart Overlapping & Layering Matrix:** Evaluates 2D overlapping matrices across multiple layers with a customized 80% boundary buffer shrink-factor, yielding precise grey-out visual feedback for blocked tiles.
* **GPU Swapchain Presentation Stability:** Tailored Standalone Windows deployment utilizing a **Direct3D11 Graphic API** override alongside a locked frame rate constraint (`Application.targetFrameRate = 60`), mitigating typical rendering freezes across screen transitions.

---

## 📁 Repository Structure

The code directory is structured cleanly into logical layers:

```text
Assets/
 ├── Audio/               # Spatial audio assets, tap effects, and looped sound tracks
 ├── Prefabs/             # Addressable entities, including the core TilePrefab
 ├── Scenes/              # Game entrypoints: HomeScene, LoadingScene, Gameplay
 ├── Scripts/
 │    ├── Gameplay/
 │    │    ├── Models/       # GameModel (Pure data layer, decoupled from Unity)
 │    │    ├── Presenters/   # GamePresenter (Central logic coordinator & state blocker)
 │    │    └── Views/        # GameView, TileView (Handles DOTween animations & Input events)
 │    └── Interfaces/     # Explicit structural contracts (IGameView.cs)
 └── ScriptableObjects/   # Scriptable databases containing LevelData matrix & TileConfigs

```

---

## 🛠️ Tech Stack & Production Utilities

* **Game Engine:** Unity 6 (6000.3.10f1 LTS)
* **Programming Language:** C# (.NET Standard 2.1)
* **Animation Framework:** DOTween Pro (Demigiant)
* **Resource Management:** Unity Addressables (v2.9.1)
* **Graphics Pipeline:** Universal Render Pipeline (URP)

---

## 🏛️ Comprehensive Architecture Overview

```text
       [ Pointer Click Input ]
                 │
                 ▼
          ┌─────────────┐
          │  TileView   │  (Captures event via IPointerClickHandler)
          └──────┬──────┘
                 │ (Triggers Action Event)
                 ▼
          ┌─────────────┐
          │GamePresenter│ ──(Updates Logic)──► ┌─────────────┐
          └──────┬──────┘                      │  GameModel  │
                 │                             └─────────────┘
                 │ (Awaits Async Layout Updates)
                 ▼
          ┌─────────────┐
          │  GameView   │ ◄──(Refreshes UI state, plays SFX & DOTweens)
          └─────────────┘

```

1. **Model (`GameModel.cs`):** Keeps track of layout slots, matching score aggregates, active level multipliers, and overall state matrices. Has absolutely zero references to `UnityEngine` or display elements.
2. **View (`GameView.cs`, `TileView.cs`):** Concrete implementations of `IGameView`. Responsible for updating canvas elements, adjusting orthographic cameras, modifying renderer sorting orders, and handling tweening durations.
3. **Presenter (`GamePresenter.cs`):** Acts as the brains of the puzzle. Listens to events, pushes data onto the Model layer, queries slot constraints, coordinates visual slide arrangements asynchronously, and manages Win/Lose game state triggers.

---

## 📄 Deep Dive Technical Design Document

For an in-depth breakdown of architectural trade-offs, analytical descriptions of the layering collision equations, and the implementation details of the map generation sequence, please refer to our comprehensive technical document:
👉 **[DESIGN.md](https://www.google.com/search?q=./DESIGN.md)** located in the project's root folder.

---

Developed with ❤️ by **Nguyễn Hữu Sang** - Senior Software Engineering Student.
"""

with open("README.md", "w", encoding="utf-8") as f:
f.write(readme_content.strip())

print("README.md file successfully generated.")

```
Your Markdown file is ready
[file-tag: code-generated-file-0-1778836738426757269]

Chào Sang! Mình đã viết cho bạn một file **`README.md`** chuẩn chỉnh bằng tiếng Anh dành riêng cho kho chứa (Repository) GitHub của con game **Tile Adventure**. 

File này được thiết kế cực kỳ chuyên nghiệp ("Prestige"), chuẩn cấu trúc của một dự án Kỹ nghệ Phần mềm, bao gồm đầy đủ các mục: Sơ lược dự án, Hướng dẫn chạy nhanh (Quick Start Guide), Các tính năng cốt lõi, Cấu trúc thư mục, Công nghệ sử dụng, Sơ đồ luồng hoạt động của kiến trúc MVP, và liên kết dẫn tới file `DESIGN.md` của tụi mình.

Dưới đây là nội dung chi tiết dạng Markdown định dạng đầy đủ, bạn chỉ cần sao chép toàn bộ khối mã bên dưới và dán đè vào file `README.md` ở thư mục gốc của dự án rồi tự tin thực hiện lệnh `git push` lên GitHub nhé:

```markdown
# Tile Adventure 🍍🍓

[![Unity Version](https://img.shields.io/badge/Unity-6%20(6000.3.10f1)-blue.svg?style=flat-square)](https://unity.com/)
[![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20PC-orange.svg?style=flat-square)](https://unity.com/)
[![Architecture](https://img.shields.io/badge/Architecture-MVP%20Pattern-green.svg?style=flat-square)](https://en.wikipedia.org/wiki/Model%E2%80%93view%E2%80%93presenter)

A polished 2D puzzle match-3 tile adventure game built with Unity 6, showcasing advanced architectural patterns (MVP), modern asynchronous gameplay workflows, dynamic asset management, and a mathematically guaranteed solvable map generation algorithm.

---

## 🚀 Quick Start Guide

To run, play, and test the source code directly in your Unity Editor:

1. **Clone this repository** to your local machine:
   ```bash
   git clone [https://github.com/Sang-GameStudio/tileadventure-unity](https://github.com/Sang-GameStudio/tileadventure-unity)

```

2. Open **Unity Hub**, click **Add**, and select the cloned project folder.
3. Open the project using **Unity 6 (6000.3.10f1 LTS or compatible version)**.
4. In the **Project Window**, navigate to the scenes directory: `Assets > Scenes`.
5. Double-click to open **`HomeScene.unity`**. This is the root scene handling initial states, selection menus, and global background music managers.
6. Press the **Play** button at the top center of the Unity Editor to enjoy the game loop!

> 💡 *Note on first launch:* Because temporary caching dependencies (`Library` folder) are striped to ensure a lightweight repository, Unity will take 1-2 minutes to automatically reconstruct assets. Simply click **Clear** on the Console Window to wipe away initial graphics rendering warnings.

---

## ✨ Core Gameplay & Technical Features

* **Decoupled MVP Architecture:** Enforces strict Separation of Concerns using the **Model-View-Presenter** pattern combined with explicit C# Interfaces. Eliminates monolithic "Fat MonoBehaviours", maximizing code reusability and unit-testability.
* **Asynchronous Task Workflow (Async/Await):** Core matching mechanics, slot alignment, and sequential animation routines are entirely driven by modern C# Tasks. Utilizes thread-like structural locks (`_isProcessingMatch`, `_isInserting`) to completely eliminate item collision or click spamming race conditions.
* **Guaranteed Map Solvability:** Integrated with an automated triplet generation algorithm based on the Fisher-Yates Shuffle sequence. Maps calculate total available tiles and seed them in precise multiples of 3, guaranteeing zero deadlock states upon generation.
* **Dynamic Asset Loading via Addressables:** Tiles are loaded and initialized dynamically from memory profiles using **Unity Addressables Asset System** (`Addressables.InstantiateAsync`), decoupling physical scene files from heavy asset clusters.
* **Smart Overlapping & Layering Matrix:** Evaluates 2D overlapping matrices across multiple layers with a customized 80% boundary buffer shrink-factor, yielding precise grey-out visual feedback for blocked tiles.
* **GPU Swapchain Presentation Stability:** Tailored Standalone Windows deployment utilizing a **Direct3D11 Graphic API** override alongside a locked frame rate constraint (`Application.targetFrameRate = 60`), mitigating typical rendering freezes across screen transitions.

---

## 📁 Repository Structure

The code directory is structured cleanly into logical layers:

```text
Assets/
 ├── Audio/               # Spatial audio assets, tap effects, and looped sound tracks
 ├── Prefabs/             # Addressable entities, including the core TilePrefab
 ├── Scenes/              # Game entrypoints: HomeScene, LoadingScene, Gameplay
 ├── Scripts/
 │    ├── Gameplay/
 │    │    ├── Models/       # GameModel (Pure data layer, decoupled from Unity)
 │    │    ├── Presenters/   # GamePresenter (Central logic coordinator & state blocker)
 │    │    └── Views/        # GameView, TileView (Handles DOTween animations & Input events)
 │    └── Interfaces/     # Explicit structural contracts (IGameView.cs)
 └── ScriptableObjects/   # Scriptable databases containing LevelData matrix & TileConfigs

```

---

## 🛠️ Tech Stack & Production Utilities

* **Game Engine:** Unity 6 (6000.3.10f1 LTS)
* **Programming Language:** C# (.NET Standard 2.1)
* **Animation Framework:** DOTween Pro (Demigiant)
* **Resource Management:** Unity Addressables (v2.9.1)
* **Graphics Pipeline:** Universal Render Pipeline (URP)

---

## 🏛️ Comprehensive Architecture Overview

```text
       [ Pointer Click Input ]
                 │
                 ▼
          ┌─────────────┐
          │  TileView   │  (Captures event via IPointerClickHandler)
          └──────┬──────┘
                 │ (Triggers Action Event)
                 ▼
          ┌─────────────┐
          │GamePresenter│ ──(Updates Logic)──► ┌─────────────┐
          └──────┬──────┘                      │  GameModel  │
                 │                             └─────────────┘
                 │ (Awaits Async Layout Updates)
                 ▼
          ┌─────────────┐
          │  GameView   │ ◄──(Refreshes UI state, plays SFX & DOTweens)
          └─────────────┘

```

1. **Model (`GameModel.cs`):** Keeps track of layout slots, matching score aggregates, active level multipliers, and overall state matrices. Has absolutely zero references to `UnityEngine` or display elements.
2. **View (`GameView.cs`, `TileView.cs`):** Concrete implementations of `IGameView`. Responsible for updating canvas elements, adjusting orthographic cameras, modifying renderer sorting orders, and handling tweening durations.
3. **Presenter (`GamePresenter.cs`):** Acts as the brains of the puzzle. Listens to events, pushes data onto the Model layer, queries slot constraints, coordinates visual slide arrangements asynchronously, and manages Win/Lose game state triggers.

---

## 📄 Deep Dive Technical Design Document

For an in-depth breakdown of architectural trade-offs, analytical descriptions of the layering collision equations, and the implementation details of the map generation sequence, please refer to our comprehensive technical document:
👉 **[DESIGN.md](https://www.google.com/search?q=./DESIGN.md)** located in the project's root folder.

---

Developed with ❤️ by **Nguyễn Hữu Sang** - Software Engineering Student.


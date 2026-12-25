<p align="center">
  <img src="icon.svg" alt="Backrooms Together Godot 4 icon" width="80" />
</p>

<h1 align="center">Godot 4 C# 3D Multiplayer Template (Backrooms Together)</h1>

<p align="center">
  <strong>Clean, Extensible 3D First-Person Multiplayer Starter Built with Godot 4 (C# / .NET), ENet &amp; Jolt Physics</strong><br />
  基於 Godot 4 (C# / .NET)、ENet 與 Jolt Physics 打造的可擴充 3D 第一人稱多人連線遊戲模板
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Godot-4.6--stable-478CBF.svg?style=flat-square&logo=godotengine&logoColor=white" alt="Godot 4" />
  <img src="https://img.shields.io/badge/Language-C%23%20%2F%20.NET%208-512BD4.svg?style=flat-square&logo=dotnet&logoColor=white" alt="C# .NET" />
  <img src="https://img.shields.io/badge/Physics-Jolt%20Physics-orange.svg?style=flat-square" alt="Jolt Physics" />
  <img src="https://img.shields.io/badge/Renderer-Forward%2B-2ea043.svg?style=flat-square" alt="Forward+" />
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-brightgreen.svg?style=flat-square" alt="MIT License" /></a>
</p>

<p align="center">
  <a href="#-english">English</a> · <a href="#-繁體中文">繁體中文</a> · <a href="#️-開發環境與快速開始-quick-start">Quick Start</a>
</p>

---

## 🇺🇸 English

### Overview

**Backrooms Together (`multiplayer_godot`)** is a lightweight, modular **Godot 4 (C# / .NET)** starter template for 3D first-person co-op, horror, or exploration multiplayer games.

- **High-Level ENet Multiplayer**: Host/Client peer setup via `ENetMultiplayerPeer`, dynamic spawning with `MultiplayerSpawner`, authoritative transform/head-rotation sync via `MultiplayerSynchronizer`, and clean disconnect teardown.
- **FPS Controller & Authority Isolation**: Smooth WASD + Sprint + Jump movement, clamped pitch/yaw look, local mesh hiding (visible to remote peers), void-fall protection during map load, and authoritative flashlight/battery controls (`SpotLight3D`).
- **Modern Engine Defaults**: Configured out of the box with **Jolt Physics (3D)** and the **Forward+** renderer.

### Quick Start

1. Install [Godot Engine 4.6+ (.NET / C# edition)](https://godotengine.org/) and [.NET 8.0 SDK](https://dotnet.microsoft.com/download).
2. Clone and import `project.godot`:
   ```bash
   git clone https://github.com/Uyen666/multiplayer_godot.git
   ```
3. To test multiplayer locally, choose **Debug → Run Multiple Instances → Run 2 Instances**, click **Host Game** in Window 1, and **Join Game** (`127.0.0.1`) in Window 2.

---

## 🇹🇼 繁體中文

一個基於 **Godot 4 (C# / .NET)** 開發的高效能 **3D 多人連線遊戲通用模板**。本專案以經典恐怖探索（Backrooms 氛圍）為原型，構建了完整且可擴充的第一人稱多人連線基礎架構。

## ✨ 核心功能 (Features)

- 🌐 **高階網絡連線 (High-Level Multiplayer)**
  - 基於 Godot `ENetMultiplayerPeer` 實現點對點（Host / Client）網路架構。
  - 使用 `MultiplayerSpawner` 實現動態玩家節點生成與管理。
  - 使用 `MultiplayerSynchronizer` 高效同步玩家的位置 (`Position`) 與頭部旋轉 (`Rotation`)。
  - 具備玩家斷線自動清理與重連容錯處理。

- 🚶‍♂️ **第一人稱玩家控制器 (FPS Player Controller)**
  - 順暢的 **WASD** 移動、衝刺 (**Sprint**) 與跳躍 (**Jump**) 機制。
  - 柔和流暢的滑鼠視角控制 (Pitch/Yaw 限制於 -89° ~ 89°，防止鏡頭翻轉)。
  - **本地玩家防遮擋機制**：自動隱藏本地玩家模型，避免相機穿模，同時對其他網路玩家保持可見。
  - **防掉落虛空保護**：在地圖載入過程中優化重力與緩慢落向地面機制，避免連線初始化的碰撞錯位問題。
  - 腳步聲音效計時器框架（區分走路與衝刺頻率）。

- 🔦 **手電筒與電池系統 (Flashlight & Battery Mechanics)**
  - 可開關的光源機制 (`SpotLight3D`)。
  - 電量持續消耗與耗盡自動關閉邏輯。
  - 提供 `RefillBattery()` API 方便未來擴充拾取電池道具。
  - 嚴格的網路權限控制（僅玩家本人可開關與消耗自己的手電筒）。

- 🖥️ **主選單與連線 UI (Main Menu UI)**
  - 提供簡潔俐落的 UI 介面，支援一鍵建立房間 (**Host Game**) 與輸入 IP 加入房間 (**Join Game**)。
  - 支援鍵盤/手把焦點自動抓取 (**Focus**)。
  - 開局/加入後自動隱藏選單並鎖定滑鼠指標。

- ⚡ **效能與物理整合 (Engine Features)**
  - 整合 **Jolt Physics Engine (3D)** 提供頂級的物理碰撞與效能。
  - 採用 **Forward+ 渲染器**，支援高質量的 3D 光影與環境渲染。

---

## 📂 專案架構 (Project Architecture)

專案採用結構化的 C# 模組設計，清晰解耦網路、玩家、玩法與 UI：

```text
backrooms-together/
├── Main.tscn                      # 主場景（包含選單、網路管理器、地圖與環境光）
├── Player.tscn                    # 玩家預製體（包含相機、手電筒、同步器與碰撞體）
├── project.godot                  # Godot 專案設定檔 (Jolt Physics, Forward+, 輸入映射)
├── Backrooms_Together.csproj      # C# .NET 專案檔
└── Scripts/                       # C# 程式碼邏輯目錄
    ├── Network/
    │   └── NetworkManager.cs      # 網路建立/加入、Peer 連線事件監聽與玩家 Spawn 管理
    ├── Player/
    │   └── Player.cs              # 玩家移動、視角控制、網路權限判斷與物理處理
    ├── Mechanics/
    │   └── Flashlight.cs          # 手電筒電量管理與開關邏輯
    └── UI/
        └── MainMenu.cs            # 主選單 UI 按鈕事件與連線觸發
```

### 核心類別簡介

| 類別 / 檔案 | 繼承類型 | 說明 |
| :--- | :--- | :--- |
| `NetworkManager.cs` | `Node` | 負責建立 ENet 伺服器/客戶端，處理 Peer 連線/斷線，並動態生成 `Player.tscn` |
| `Player.cs` | `CharacterBody3D` | 處理玩家移動、重力、跳躍、視角旋轉、網路權限驗證 (`IsMultiplayerAuthority`) |
| `Flashlight.cs` | `SpotLight3D` | 管理手電筒開關狀態、電量耗損與補充 |
| `MainMenu.cs` | `Control` | 提供 Hosting 及 Joining 遊戲的 UI 觸發介面 |

---

## 🛠️ 開發環境與快速開始 (Quick Start)

### 需求條件 (Prerequisites)
- [Godot Engine 4.6+](https://godotengine.org/) (**C# / .NET** 版本)
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) 或更新版本

### 執行與測試 (Running the Project)

1. **複製專案 (Clone repository)**
   ```bash
   git clone https://github.com/Uyen666/multiplayer_godot.git
   cd multiplayer_godot
   ```
2. **使用 Godot 開啟專案**
   - 開啟 Godot Engine，點擊 `Import` 並選擇 `project.godot`。
3. **單機雙開測試多人連線 (Local Testing)**
   - 在 Godot 編輯器頂部選單中點選 **Debug -> Run Multiple Instances -> Run 2 Instances**。
   - 視窗 1：點擊 **Host Game**。
   - 視窗 2：保持 IP 為 `127.0.0.1`，點擊 **Join Game**。
   - 即可在同一台電腦上測試兩人連線與動態同步！

---

## 🎮 預設控制按鍵 (Default Keybindings)

| 操作 | 按鍵 |
| :--- | :--- |
| **前後左右移動** | `W` / `A` / `S` / `D` |
| **衝刺 (Sprint)** | `Left Shift` |
| **跳躍 (Jump)** | `Space` |
| **切換手電筒** | `F` |
| **解鎖滑鼠** | `Esc` (UI Cancel) |
| **鎖定滑鼠** | `滑鼠左鍵 (Left Click)` |

---

## 🚀 未來發展性與擴充 Roadmap (Scalability & Potential)

此專案作為一個通用的 **3D 多人連線遊戲框架**，具備高度擴充性，未來可輕鬆延伸至以下方向：

### 1. 🗺️ 隨機迷宮/無限關卡生成 (Procedural Level Generation)
- **架構銜接**：在 `Main.tscn` 中引入 `TileMap3D` 或程式化區塊生成演算法 (ProcGen / Seed-based Dungeon Generator)。
- **連線同步**：伺服器生成 Seed 後廣播給所有 Client，實現多人在同一隨機地圖中探索。

### 2. 👹 敵對 AI 與怪物同步 (Hostile Entity & AI Synchronization)
- 利用 Godot 的 `NavigationAgent3D` 構建追逐玩家的怪物 AI。
- 由 Server 端單獨計算 AI 路徑與狀態，並透過 `MultiplayerSynchronizer` 同步怪物位置與動畫給所有 Client。

### 3. 🎒 道具互動與背包系統 (Inventory & Interaction System)
- **RayCast3D 互動**：擴充玩家的 `RayCast3D` 探測前方的物品（如電池、鑰匙、鑰匙卡、醫療包）。
- **手電筒電量補充**：撿起電池時呼叫 `Flashlight.RefillBattery(amount)`。

### 4. 🎙️ 語音與音效系統 (Proximity Voice Chat & Spatial Audio)
- 整合 **Godot VOIP / Steam Audio**，實現距離越近聲音越響的「近距離語音聊天 (Proximity Chat)」，大幅提升合作恐怖遊戲的沉浸感。

### 5. 🌐 Steam 大廳與專用伺服器 (Steam API Integration)
- 導入 `GodotSteam` C# 綁定，將 ENet 替換或封裝為 Steam P2P Networking。
- 支援 Steam 好友邀請、Lobby 大廳列表與 NAT 打洞 (P2P Hole Punching)。

---

## 📜 授權條款 (License)

本專案採用 [MIT License](LICENSE) 授權，您可以自由地商業使用、修改與散佈此模板。

---

> 🎉 **歡迎 Fork 與 Star！** 如果此模板對您的 3D 多人遊戲開發有所幫助，請給個 Star 鼓勵！

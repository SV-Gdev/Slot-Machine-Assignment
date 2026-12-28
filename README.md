# SlotGame (Unity 2D/UI Slot Machine)

> **Live WebGL Demo:** **[https://slotmachine-wheat.vercel.app/](https://slotmachine-wheat.vercel.app/)**  
> Case-Study Route: **[`/projects/slot-game`](https://slotmachine-wheat.vercel.app/projects/slot-game)** &bull; Pure Cabinet Mode: **[`?hud=0`](https://slotmachine-wheat.vercel.app/?hud=0)**

A modular 2D/UI slot machine game built in **Unity 2022.3 LTS** featuring a multi-scene flow (`MainMenuScene` -> `SampleScene`), weighted reel outcomes, free-spin rewards, audio-synchronized UI locking, and WebGL build support.

## Overview

SlotGame pairs an arcade-lounge presentation with a decoupled gameplay and feedback architecture:

- **Scene Flow:** Starts in `MainMenuScene` (Build Index `0`) with `PLAY` and `EXIT` navigation wired through `MainMenuManager`, then transitions into `SampleScene` (Build Index `1`) for active spins.
- **Modular Prefab Strategy:** Separates reusable UI elements (`MainMenuUI` containing `Title`, `Play`, `Exit`, and `MainMenuManager`, while keeping `Background` and audio controllers outside accidental prefab overrides) from scene-bound gameplay entities like `SlotMachine`.
- **Visual & UI Polish:** Uses TextMeshPro (`MessageText` inside `MessagePanel`) styled with a warm gold `#FFE28A` fill and dark indigo outline for readability over the cabinet tray, paired with credit and free-spin synchronization via `SlotFeedback`.
- **Input & Audio Gating:** `SlotMachine` locks `BetMenu` during spins, win/lose voice lines, and low-credit alerts so players cannot queue overlapping spins or interrupt outcome feedback.

## Core Gameplay & Rules

`SlotMachine` seeds non-matching initial reels on startup (preventing an accidental 3-of-a-kind before the first pull), deducts bets or consumes free spins, triggers `LeverAnimator`, spins `reelLeft`, `reelMiddle`, and `reelRight` concurrently with staggered sequential stops (`0.80s`, `1.35s`, `1.90s`, plus `+0.55s` near-miss tease on `reelRight` when the first two reels match), and evaluates 3-of-a-kind payouts:

| Index | Symbol | Weight | Payout Multiplier | Free Spins |
| :---: | :--- | :---: | :---: | :---: |
| `0` | `7` | `1` | `150x` | `0` |
| `1` | `Cherry` | `4` | `5x` | `0` |
| `2` | `Bell` | `3` | `10x` | `0` |
| `3` | `BAR` | `2` | `25x` | `3` |

## Bonus & Feedback Features

- **Free Spins & Compact Win Banners:** Hitting three `BAR` symbols awards `3` free spins (`freeSpinsRemaining`) and formats bonus payouts compactly (for example, `BAR 3x +250G +3FS`). During free spins, `SetCredits` displays `{credits}G  (FreeSpin-   {freeSpins})`.
- **Audio-Synchronized Panel Lock:** `SlotFeedback.ShowWinMessage` and `ShowLoseMessage` return the played `AudioClip` length (`PlayOutcomeClip`), and `SlotMachine.SpinSequence` awaits `WaitForOutcomeAudio` before re-enabling `BetMenu`—keeping the right-side panel locked until winning or frustrated voice lines finish.
- **Insufficient Credits Sequence:** When `freeSpinsRemaining <= 0` and `credits < betAmount`, `StartSpin` runs `InsufficientCreditsSequence`, displaying `"Not enough credits"`, playing `insufficientCreditsClip`, and gating `BetMenu` for the duration of the clip.
- **Dedicated Outcome Audio Source:** Uses `feedbackAudioSource` with `PlayOneShot` at `outcomeVolume` so outcome cues stay independent of looping background music.

## Spin Choreography, Anticipation & Visual Feedback

- **Concurrent Spin, Sequential Stop Cascade:** All three reels launch together and lock one at a time (`Reel_left` -> `Reel_middle` -> `Reel_right`) with configurable stagger timings (`0.80s`, `1.35s`, `1.90s`) so outcomes read as a paced reveal rather than a simultaneous freeze.
- **Near-Miss Anticipation Tease:** When the first two reels match (`r1 == r2`), `SlotMachine.cs` adds a bonus duration (`rightNearMissBonusDuration`, default `0.55s`) to `Reel_right` to heighten suspense before the final stop.
- **Binary Outcome Glow Polarity:** Replaced per-symbol win-only coloring with a clear emotional signal—pulsing gold (`#FFE28A`) behind matching symbols and on the `JACKPOT` sign for wins, versus a red glow behind the reels on mismatches.
- **Isolated Marquee Sign Glow (`JackpotSignGlow`):** Uses a twin-layer / cropped overlay approach (`JackpotSignGlow.cs` + `jacky.png`) so the `JACKPOT` arch can pulse independently without washing out `MachineFrame` or clipping nearby UI.
- **Inspector-Driven Polish Controls:** Timing (`leftSpinDuration`, `middleSpinDuration`, `rightSpinDuration`), `rightNearMissBonusDuration`, and outcome-color fields (`matchGoldColor`, `mismatchRedColor`) are exposed as serialized parameters so tuning and QA iterations happen directly in Unity without code edits.

## Project Structure (Key Scripts & Scenes)

- `Slot Machine Assignment/Assets/Scenes/MainMenuScene.unity` — Title screen, `PLAY`/`EXIT` flow, and background music setup.
- `Slot Machine Assignment/Assets/Scenes/SampleScene.unity` — Main slot machine cabinet, reels, lever, `BetMenu`, `MessagePanel`, and `SlotFeedback`.
- `Slot Machine Assignment/Assets/Scripts/SlotMachine.cs` — Weighted RNG, concurrent-spin/sequential-stop coroutine, near-miss tease, payout/free-spin rules, and audio-synced `BetMenu` lock.
- `Slot Machine Assignment/Assets/Scripts/SlotFeedback.cs` — Credits/free-spin formatting, `MessagePanel` updates, win/lose/low-credit clips, and `WaitForOutcomeAudio`.
- `Slot Machine Assignment/Assets/Scripts/ReelWinGlow.cs` — Pulsing reel backdrop glow driven by binary outcome polarity (gold `#FFE28A` on wins, red on mismatches).
- `Slot Machine Assignment/Assets/Scripts/JackpotSignGlow.cs` — Isolated marquee arch overlay pulse for the `JACKPOT` sign on 3-of-a-kind wins.
- `Slot Machine Assignment/Assets/Prefabs/UI/` — Modular UI prefabs (`MainMenuUI` components and shared UI elements).
- `Slot Machine Assignment/Build/` — Pre-built Unity WebGL output (Brotli-compressed `.br` assets + custom arcade-lounge web wrapper).

## Sound Design & Ideas to Make It More Interesting

Sound is one of the biggest levers for making a slot game feel tactile rather than mechanical:

- **Voice & Personality Cues:** Keep the frustrated/losing voice lines short and punchy with slight pitch/clip variation so repeated misses stay funny instead of fatiguing, and pair big `7` jackpots with a layered chime + crowd/fanfare swell.
- **Reel Anticipation & Staggered Stops:** Add subtle tick/ratchet sounds during reel travel and a distinct "thud" on each reel stop (`reelLeft`, `reelMiddle`, `reelRight`). When the first two reels match (`7-7` or `BAR-BAR`), a rising tension hum before the third reel lands makes near-misses electric.
- **Bet & Lever Foley:** Give `Bet10G` / `Bet50G` / `Bet100G` ascending coin-clink pitches, and sync a mechanical clack to `LeverAnimator.Pull()`.
- **Free-Spin Mode Shift:** Slightly duck or filter `BackgroundMusic` during free-spin streaks and play a celebratory sting when `freeSpinsRemaining` activates.
- **Ducking & Anti-Overlap:** Route `feedbackAudioSource` and `BackgroundMusic` cleanly so voice lines never get buried, and keep `WaitForOutcomeAudio` bounded by `clipLength` so a failed WebGL decode can never soft-lock `BetMenu`.

## Building & Running the WebGL Build

### 1. Rebuilding WebGL from Unity (Optional)

1. Open `Slot Machine Assignment/` in **Unity 2022.3 LTS** with **WebGL Build Support** installed.
2. Open **File > Build Settings**, verify `MainMenuScene` (`0`) and `SampleScene` (`1`) are checked, and switch the platform to **WebGL**.
3. Export to `Slot Machine Assignment/Build` (back up `Slot Machine Assignment/Build/index.html` and `Slot Machine Assignment/Build/TemplateData/` first if Unity overwrites the template, or copy only the `Build/` binary folder).

### 2. Running Locally

The WebGL build in `Slot Machine Assignment/Build` uses Brotli compression (`.br` files), so opening `index.html` directly from the filesystem (`file://`) or with a basic static server that does not set `Content-Encoding: br` will fail to load.

Use the included Node.js server (`server.js`), which serves `Slot Machine Assignment/Build` with the required `Content-Encoding: br` / `gzip` and `application/wasm` headers:

```bash
node server.js
```

Or:

```bash
npm start
```

On Windows, you can also double-click `run-webgl.bat` (or set the `PORT` environment variable to customize the port).

- **Showcase Routes:** Supports `/` (default showcase), `/projects/slot-game` (case-study route), and `?hud=0` (Pure Cabinet Mode, hiding the case-study tabs, metadata strip, and telemetry sidebar).
- **Live JS <-> Unity Telemetry:** [`SlotTelemetry.jslib`](Slot%20Machine%20Assignment/Assets/Plugins/WebGL/SlotTelemetry.jslib) and [`SlotTelemetryBridge.cs`](Slot%20Machine%20Assignment/Assets/Scripts/SlotTelemetryBridge.cs) are wired into `SlotMachine` and `MainMenuManager`. Rebuild WebGL from **Unity 2022.3 LTS** into `Slot Machine Assignment/Build` whenever you update C# scripts so the compiled `.wasm.br` streams live events to the browser sidebar.

### 3. Deploying to Vercel

This repo includes [`vercel.json`](vercel.json) and [`scripts/build-vercel.js`](scripts/build-vercel.js), which stage the WebGL build and audio clips into `dist/` via `npm run build` and apply the required Brotli/Gzip `Content-Encoding` and `application/wasm` headers automatically.

- Live deployment: **[https://slotmachine-wheat.vercel.app/](https://slotmachine-wheat.vercel.app/)**
- To redeploy via CLI:
  ```bash
  npx vercel --prod
  ```

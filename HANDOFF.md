# HANDOFF.md — live state (update every task)

## Claim
- Active agent: None
- Active task: None
- Branch: agent/copilot-merge-meta
- Started: —
- Last agent: Copilot
- Last commit: [Copilot] Add persistent merge-meta layer (see git log)

## Done
- Registered the Unity project with `AGENTS.md`, `PROJECT.md`, `HANDOFF.md`, `.github/muse-instructions.md`, and a Unity `.gitignore`.
- Recorded confirmed project facts and marked unconfirmed details as TODO.
- Initialized Git on `main` and created the initial baseline commit.
- Created `Assets/_Project` folders for Scripts/Core, Gameplay, UI, Editor, Scenes, Prefabs, Sprites, Audio, and Tests.
- Created `Assets/_Project/Scenes/Main.unity` with a Canvas using Scale With Screen Size at 1080 x 1920 and a GameManager.
- Implemented the endless conveyor-sort core: pooled circle, square, and triangle items; matching coral, blue, and yellow bins; wrong-bin shake/return; six-slot jam/loss; score counter; and restart.
- Built the interface at runtime with procedural outlined graphics, a safe-area root, portrait scaling, Screen Space Overlay rendering, and an Input System UI EventSystem.
- Added the required CanvasRenderer to procedural shapes so items, bins, and restart controls render.
- Imported Unity-bundled TextMesh Pro Essentials; no external art assets were added.
- Added validated ScriptableObject level definitions and catalog, plus 10 starter levels in `Assets/_Project/Resources/SortLevels/`.
- Added level selection, locked-level display, finite item counts, dynamic matching bins, win/loss and next-level/replay flow, time/mistake-based 1–3 star awards, and PlayerPrefs saves for unlocked levels, stars, and best scores.
- Adjusted level-tile details to three lines after the first runtime menu capture showed crowding.
- Verified all 10 levels increase in difficulty, level 1 awards three stars, level 2 awards two stars under the smoke scenario, best records do not regress, next-level flow starts level 2, wrong-bin return and mistake counting work, belt-full loss occurs, and pooled items return.
- Unity recompile succeeded; final Console ground truth reported 0 errors and 0 warnings, with no compilation failure. Play Mode was stopped; auto-tick and Run In Background are off.
- Fixed overlay button duplication by hiding the gameplay Level Select button while the jam or win overlay is open; repositioned both modal buttons below the color bins.
- Anchored the level-select title and subtitle to the safe-area top with a 170-unit title margin.
- Play Mode verification passed: level 3 jammed naturally, all 10 items sorted to win, and level select reopened. Each overlay had exactly one visible Level Select button with no overlap against the coral or blue bin.
- Added a reskinnable five-tier merge economy in `SortMergeConfig`, persistent inventory/currencies and per-level star reward tracking in `SortMergeProgress`, and a runtime merge board reachable from level select.
- Completing levels grants 25 coins, one token, and two tier-1 starters per newly earned star; merging two matching items consumes them, creates the next tier, and awards its configured coins. The win overlay reports rewards.
- Verified a tier-1 merge created one tier-2 item and awarded 5 coins; level 1 granted 3 stars and 75 coins, 3 tokens, and 6 tier-1 items exactly once. Repeating the same-star reward check granted nothing.
- Verified next-level progression to level 2, belt-jam loss, and return to level select. After stopping and restarting Play Mode, the tested totals persisted (80 coins, 3 tokens, 6 tier-1 items, 1 tier-2 item).
- Restored all 12 captured PlayerPrefs keys to their pre-test values and removed the temporary verification scripts.
- Unity recompile completed without errors. Final Console ground truth: 0 errors, 0 warnings, `compilationFailed=false`; Play Mode stopped and auto-tick disabled.

## Half-done
- None.

## Next (in order)
1. Confirm the target platforms and build configuration.
2. Verify touch interaction on a target device after the platforms are chosen.

## Known bugs / risks
- Target platforms, build configuration, and any non-procedural content/licensing details remain TODO in `PROJECT.md`.
- Manual touch interaction on a device has not been tested. Merge-board captures used the Editor's 962 x 487 landscape Game view; portrait rendering was not captured.
- The project is on Unity 6000.5.0f1; no Editor or package upgrade was made.
- Editor quality remains Very Low; this setting predates the level-system work.
- The overlay and merge-board captures used the Editor's 962 x 487 landscape Game view. The level-select title padding was checked against portrait safe-area bounds, but no portrait viewport capture was taken.

## How to test current state
- Open `Assets/_Project/Scenes/Main.unity` and enter Play Mode. Select an unlocked level; tap each moving shape and its matching color bin. Wrong bins return the shape and count as a mistake. Sort every item to see score/stars, then use Next Level or Play Again. Leave items unsorted until the belt fills to see the loss flow.
- Deterministic Play Mode smoke checks passed for all 10 increasingly difficult definitions, three stars on level 1, two stars on level 2, saved unlocks/stars/best scores and non-regression, next-level flow, wrong-bin recovery/mistake count, full-belt loss, menu flow, and pooled-item recovery. The temporary smoke runner was removed.
- UI-fix Play Mode checks passed on level 3: normal spawning/advancing caused a jam, sorting 10 items correctly reached the win overlay, and both overlays showed one Level Select button below the color bins. Level select showed a title anchored 170 UI units inside the safe-area top. Temporary test progress was restored.
- Merge-meta Play Mode checks passed: on a fresh merge save, two tier-1 items merged into one tier-2 item for 5 coins; completing level 1 granted 3 stars and 75 coins, 3 tokens, and 6 starter items once. Next level reached level 2, a full belt caused a jam, and level select reopened.
- After stopping/restarting Play Mode, merge progress persisted at 80 coins, 3 tokens, 6 tier-1 items, and 1 tier-2 item. All 12 captured PlayerPrefs keys were restored afterward; the temporary `AgentScripts/MergeMeta*.cs` helpers were removed.
- Unity script recompile succeeded; final Console ground truth: 0 errors, 0 warnings, `compilationFailed=false`. The earlier first-run TMP outline exception was fixed and did not recur; no new errors remained.
- Final menu capture: `C:\Users\Mudasir\.copilot\session-state\a0111ce3-db99-4527-94a1-450663ddf0d4\files\level-menu-pass-2.png`. Editor Game view was landscape; a portrait-device capture was not performed.
- Final merge-board capture: `C:\Users\Mudasir\.copilot\session-state\a0111ce3-db99-4527-94a1-450663ddf0d4\files\merge-board-final.png` (962 x 487 landscape).
- UI captures: `C:\Users\Mudasir\.copilot\session-state\a0111ce3-db99-4527-94a1-450663ddf0d4\files\ui-jam-original-size.png`, `ui-win-original-size.png`, and `ui-menu-original-size.png` (962 x 487 landscape).
- Play Mode is stopped, `autoTick` is false, and final Console ground truth is 0 errors and 0 warnings.

## Agent log (newest first)
- 2026-12-21 [Copilot] Add persistent merge-meta layer — Added the five-tier merge board, reskinnable economy, star-based rewards, and saved currencies/inventory; verified merging, reward idempotency, level flow, persistence, and a clean Console.
- 2026-12-21 [Copilot] Fix overlay buttons and level-select safe title padding — Removed duplicated Level Select buttons from modal views, moved modal navigation below bins, and anchored the menu heading to the safe area; Play Mode checks passed.
- 2026-12-21 [Copilot] Add data-driven level progression — Added 10 ScriptableObject levels, saved progression, level selection, scoring, and win/next/loss flow; Play Mode smoke checks passed.
- 2026-12-20 [Copilot] Implement conveyor sorting core — Added the pooled sorting loop, procedural UI, Canvas visibility fixes, and Play Mode verification.
- 2026-12-20 [Copilot] Project folders and Main scene — Folder scaffold and Main scene created; Console verified with no errors; Play Mode stopped.
- 2026-12-20 [Copilot] Project registration and baseline — docs and Unity ignore rules added; baseline committed on `main`.

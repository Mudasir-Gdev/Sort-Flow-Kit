# PROJECT.md — project description (single source of truth)

Every agent reads this before working. Update it when facts change;
do not keep a second description anywhere else.

## Identity
- Name: Sort Flow Kit
- One-line description: A Unity Universal 2D template kit for conveyor sorting and merge puzzle games.
- Owner: Mudasir (SteadySnail)
- Created: 2026-12-20
- Status: In development (playable conveyor-sort core with 10 data-driven levels, saved progression, and a persistent merge-meta layer)

## Player / user
- Who it is for: Unity developers and puzzle-game creators using the kit.
- Core loop (what the player does, in 2-3 lines): Choose an unlocked level, then sort its colored geometric items into matching bins as they move along the conveyor. A wrong bin returns the item to the belt and counts as a mistake; sorting every item wins, while a full belt loses. Earn up to three stars, unlock the next level, and receive merge-board rewards. On the merge board, combine two items of the same tier to create one item of the next tier.
- Session length: A finite level of 8–24 items; duration depends on level and sorting speed.

## Platform & stack
- Engine / framework + version: Unity 6000.5.0f1.
- Template / render pipeline: Universal Render Pipeline 17.5.0 with a 2D Renderer asset at `Assets/Settings/Renderer2D.asset`.
- Target platforms (in order): TODO: confirm. Main UI and the project default orientation are portrait.
- Key packages (name + why): Universal Render Pipeline 17.5.0 (2D rendering); Input System 1.19.0 and uGUI 2.5.0 (Canvas input and controls); TextMesh Pro (runtime text).

## Architecture map
- Main scenes: `Assets/_Project/Scenes/Main.unity` (entry scene with a 1080 x 1920 Screen Space Overlay Canvas and the GameManager controller); `Assets/Scenes/SampleScene.unity` remains the original starter scene.
- Main scripts / systems (path -> job): `Assets/_Project/Scripts/Core/SortGameTypes.cs` (shape/color/state enums and palette); `SortLevelDefinition.cs` and `SortLevelCatalog.cs` (validated ScriptableObject level data and ordered catalog); `SortLevelProgress.cs` (PlayerPrefs unlocks, stars, and best scores); `SortMergeConfig.cs` (merge tiers, shapes/colors, rewards, and economy tuning); `SortMergeProgress.cs` (PlayerPrefs inventory, coins, tokens, and idempotent level rewards); `Assets/_Project/Scripts/Gameplay/ConveyorGameController.cs` (runtime menus, finite level loop, sorting, pooling, scoring, and win/loss flow); `Assets/_Project/Scripts/Gameplay/ConveyorItemView.cs` (clickable pooled item); `Assets/_Project/Scripts/UI/ProceduralShapeGraphic.cs` (outlined geometric graphics); `SortMergeBoardScreen.cs` (runtime uGUI merge board); `Assets/_Project/Scripts/UI/SafeAreaFitter.cs` (safe-area layout); `Assets/_Project/Scripts/Editor/StarterSortLevelAssets.cs` (editor command to generate starter data).
- Save data (what, where): Highest unlocked level, maximum stars, and best score per level are saved with `PlayerPrefs` under the `SortFlowKit.Progress.*` keys. Merge inventory by tier, coins, tokens, initialization state, and the number of stars already rewarded per level are saved under `SortFlowKit.Merge.*`.
- Level / content data (format, where): `SortLevelDefinition` ScriptableObjects in `Assets/_Project/Resources/SortLevels/Levels/` define available shapes/colors, item count, belt speed, bin colors/count, and target time. `SortLevelCatalog.asset` orders and validates the 10 starter levels for Resources loading.

## Merge economy
- `SortMergeConfig` is the central reskin/tuning class. Its five tiers are Pip (circle/coral), Pebble (square/blue), Stone (triangle/yellow), Crystal (circle/blue), and Crown (triangle/coral).
- A merge consumes two items of one tier, creates one of the next tier, and awards that tier's configured merge coins: 5, 15, 40, and 100 coins for tiers 2–5.
- A new star on a level grants 25 coins, one token, and two tier-1 starter items. Replaying a level at the same or lower star count grants no duplicate reward; a better result grants only the newly earned stars' rewards.
- A new save starts with two tier-1 items. The level-select screen opens the merge board; its Back button returns to level select. There are no purchases or other online/economy services.

## Art, audio, assets
- Style: Flat, outlined geometry on warm neutral and slate surfaces, with teal accents and coral, blue, and yellow item/bin colors.
- Asset sources + licences (own / CC0 / bought — proof where): Gameplay shapes and UI are drawn procedurally; no external art or audio assets are used. Unity-bundled TextMesh Pro Essentials are imported.
- Fonts: Unity-bundled LiberationSans SDF through TextMesh Pro.

## Monetization / purpose
- Earns by: The sellable product is the template kit; the published game is a free demo only. Store and pricing details: TODO: confirm.
- Store accounts / IDs location (never the secret values here): TODO: confirm.

## Decisions (dated, newest first)
- 2026-12-20 — Keep the Sort Flow Kit as the sellable product and the published game as a free demo.
- 2026-12-20 — Use procedural geometric shapes and the neutral/slate, coral, blue, yellow, and teal palette for the sorting core; no art assets were requested.
- 2026-12-21 — Use finite ScriptableObject-driven levels; award 1–3 stars from mistakes and completion time, save progress with PlayerPrefs, and unlock the next level on completion.
- 2026-12-21 — Add a persistent, reskinnable five-tier merge board; merge equal tiers, reward newly earned level stars, and save inventory/currencies with PlayerPrefs.

## Do not touch / known constraints
- Keep Unity-generated folders and editor output out of source control.
- Target platforms and asset licensing beyond the current procedural visuals remain TODO until confirmed. Manual touch play on a device has not been tested.

## How to run & test
- Open: Open this project with Unity 6000.5.0f1.
- Play: Open `Assets/_Project/Scenes/Main.unity` and enter Play Mode. From level select, open Merge Board to inspect inventory and currencies; tap a tier row marked MERGE when it has at least two items. Back returns to level select. Complete an unlocked level to earn stars and the configured one-time-per-new-star rewards, then use Next Level to continue; leaving the belt unsorted until it fills causes a loss.
- Build: Target platforms and build configuration: TODO: confirm.

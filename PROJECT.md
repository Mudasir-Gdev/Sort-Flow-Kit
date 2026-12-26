# PROJECT.md — project description (single source of truth)

Every agent reads this before working. Update it when facts change;
do not keep a second description anywhere else.

## Identity
- Name: Sort Flow Kit
- One-line description: A Unity Universal 2D template kit for conveyor sorting and merge puzzle games.
- Owner: Mudasir (SteadySnail)
- Created: 2026-12-20
- Status: In development (10 data-driven levels, saved progression, merge meta, boosters, and an in-game shop)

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
- Main scripts / systems (path -> job): `Assets/_Project/Scripts/Core/SortGameTypes.cs` (shape/color/state enums and palette); `SortLevelDefinition.cs` and `SortLevelCatalog.cs` (validated ScriptableObject level data and ordered catalog); `SortLevelProgress.cs` (PlayerPrefs unlocks, stars, and best scores); `SortMergeConfig.cs` (merge tiers, booster tuning, rewards, and economy values); `SortMergeProgress.cs` (PlayerPrefs inventory, currencies, booster counts, and idempotent level rewards); `Assets/_Project/Scripts/Gameplay/ConveyorGameController.cs` (menus, level loop, sorting, pooling, boosters, scoring, and win/loss flow); `Assets/_Project/Scripts/Gameplay/ConveyorItemView.cs` (clickable pooled item); `Assets/_Project/Scripts/UI/ProceduralShapeGraphic.cs` (outlined geometric graphics); `SortMergeBoardScreen.cs` (runtime uGUI merge board); `SortBoosterShopScreen.cs` (runtime coin/token booster shop); `Assets/_Project/Scripts/UI/SafeAreaFitter.cs` (safe-area layout); `Assets/_Project/Scripts/Editor/StarterSortLevelAssets.cs` (editor command to generate starter data); `SortFlowLevelEditorWindow.cs` and `SortLevelAssetValidator.cs` (edit, duplicate, and validate level assets).
- Save data (what, where): Highest unlocked level, maximum stars, and best score per level are saved with `PlayerPrefs` under `SortFlowKit.Progress.*`. Merge inventory, coins, tokens, initialization state, and stars already rewarded per level are saved under `SortFlowKit.Merge.*`. Booster initialization and owned counts use separate `SortFlowKit.Boosters.*` keys.
- Level / content data (format, where): `SortLevelDefinition` ScriptableObjects in `Assets/_Project/Resources/SortLevels/Levels/` define available shapes/colors, item count, belt speed, bin colors/count, and target time. `SortLevelCatalog.asset` orders 20 levels (10 starter + 10 generated) for Resources loading. **Sort Flow > Level Editor** edits and duplicates these same assets; **Sort Flow > Level Generator** generates new seeded levels (Easy/Medium/Hard) and validates each with the 6A validator before adding it. Validation checks well-formed data, not every random spawn outcome; stars and rewards are shared rules/config, not per-level fields.

## Merge economy
- `SortMergeConfig` is the central reskin/tuning class. Its five tiers are Pip (circle/coral), Pebble (square/blue), Stone (triangle/yellow), Crystal (circle/blue), and Crown (triangle/coral).
- A merge consumes two items of one tier, creates one of the next tier, and awards that tier's configured merge coins: 5, 15, 40, and 100 coins for tiers 2–5.
- A new star on a level grants 25 coins, one token, and two tier-1 starter items. Replaying a level at the same or lower star count grants no duplicate reward; a better result grants only the newly earned stars' rewards.
- A new save starts with two tier-1 items. The level-select screen opens the merge board; its Back button returns to level select. The kit has no real-money purchases, ads, or online features.
- Each booster starts with one use. Slow Belt halves belt advancement for 10 seconds; Clear Colour removes the most common belt colour and awards 100 points per item; Shuffle Belt reorders occupied belt slots. The shop prices are 50/75/50 coins, and a 3-token bundle adds three of each booster. These values live in `SortMergeConfig`.
- The booster shop uses only earned in-game currencies.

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
- 2026-12-22 — Add three configurable boosters and a persistent coin/token shop; preserve existing level and merge progress.
- 2026-12-22 — Reuse the existing level ScriptableObjects for editing and validation; do not claim random-run solvability.

## Do not touch / known constraints
- Keep Unity-generated folders and editor output out of source control.
- Target platforms and asset licensing beyond the current procedural visuals remain TODO until confirmed. Manual touch play on a device has not been tested.

## How to run & test
- Open: Open this project with Unity 6000.5.0f1.
- Play: Open `Assets/_Project/Scenes/Main.unity` and enter Play Mode. From level select, open Booster Shop to buy boosters with coins or the token bundle, then select a level and use the HUD boosters; use Merge Board to inspect or merge inventory. Complete levels to earn stars and one-time rewards, or leave items unsorted until the belt jams. To edit level assets, open **Sort Flow > Level Editor**.
- Build: Target platforms and build configuration: TODO: confirm.

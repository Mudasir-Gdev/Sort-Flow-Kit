# PROJECT.md — project description (single source of truth)

Every agent reads this before working. Update it when facts change;
do not keep a second description anywhere else.

## Identity
- Name: Sort Flow Kit
- One-line description: A Unity Universal 2D template kit for conveyor sorting and merge puzzle games.
- Owner: Mudasir (SteadySnail)
- Created: 2026-12-20
- Status: In development (playable conveyor-sort core; merge and level content are not implemented)

## Player / user
- Who it is for: Unity developers and puzzle-game creators using the kit.
- Core loop (what the player does, in 2-3 lines): Tap one of three geometric shapes moving along the conveyor, then tap the bin with its matching color. A wrong bin shakes the shape back to the belt; when all six slots fill, the run ends. Restart and try to beat the sorted-item count.
- Session length: Endless run until the belt jams; duration depends on sorting speed.

## Platform & stack
- Engine / framework + version: Unity 6000.5.0f1.
- Template / render pipeline: Universal Render Pipeline 17.5.0 with a 2D Renderer asset at `Assets/Settings/Renderer2D.asset`.
- Target platforms (in order): TODO: confirm. Main UI and the project default orientation are portrait.
- Key packages (name + why): Universal Render Pipeline 17.5.0 (2D rendering); Input System 1.19.0 and uGUI 2.5.0 (Canvas input and controls); TextMesh Pro (runtime text).

## Architecture map
- Main scenes: `Assets/_Project/Scenes/Main.unity` (entry scene with a 1080 x 1920 Screen Space Overlay Canvas and the GameManager controller); `Assets/Scenes/SampleScene.unity` remains the original starter scene.
- Main scripts / systems (path -> job): `Assets/_Project/Scripts/Core/SortGameTypes.cs` (shape/color/state enums and palette); `Assets/_Project/Scripts/Gameplay/ConveyorGameController.cs` (runtime UI, spawn/advance loop, sorting, pooling, loss and restart); `Assets/_Project/Scripts/Gameplay/ConveyorItemView.cs` (clickable pooled item); `Assets/_Project/Scripts/UI/ProceduralShapeGraphic.cs` (outlined geometric graphics); `Assets/_Project/Scripts/UI/SafeAreaFitter.cs` (safe-area layout).
- Save data (what, where): No persistent save data is implemented.
- Level / content data (format, where): No level assets are implemented; the current core uses a randomized endless run.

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

## Do not touch / known constraints
- Keep Unity-generated folders and editor output out of source control.
- Target platforms, merge rules, level progression, and asset licensing beyond the current procedural visuals remain TODO until confirmed.

## How to run & test
- Open: Open this project with Unity 6000.5.0f1.
- Play: Open `Assets/_Project/Scenes/Main.unity` and enter Play Mode. Tap a shape, then its matching color bin. A wrong bin returns the shape to the belt; sort items before all six belt slots fill. Use Play Again after a jam.
- Build: Target platforms and build configuration: TODO: confirm.

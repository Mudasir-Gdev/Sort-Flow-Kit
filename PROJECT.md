# PROJECT.md — project description (single source of truth)

Every agent reads this before working. Update it when facts change;
do not keep a second description anywhere else.

## Identity
- Name: Sort Flow Kit
- One-line description: A Unity Universal 2D template kit for conveyor sorting and merge puzzle games.
- Owner: Mudasir (SteadySnail)
- Created: 2026-12-20
- Status: In development (project setup; gameplay is not implemented)

## Player / user
- Who it is for: Unity developers and puzzle-game creators using the kit.
- Core loop (what the player does, in 2-3 lines): The kit is intended to support puzzle levels built around conveyors, sorting, and merging. The published game is a free demo of the kit, not the sellable product. Exact player actions and level rules: TODO: confirm.
- Session length: TODO: confirm.

## Platform & stack
- Engine / framework + version: Unity 6000.5.0f1.
- Template / render pipeline: Universal Render Pipeline 17.5.0 with a 2D Renderer asset at `Assets/Settings/Renderer2D.asset`.
- Target platforms (in order): TODO: confirm.
- Key packages (name + why): Universal Render Pipeline 17.5.0 (2D rendering); Input System 1.19.0 (input); 2D Tilemap Extras 8.0.3 (tilemap tooling); 2D Animation 15.1.0 (2D animation tooling). Actual use in the kit: TODO: confirm.

## Architecture map
- Main scenes: `Assets/_Project/Scenes/Main.unity` (project entry scene with a Canvas and empty GameManager); `Assets/Scenes/SampleScene.unity` remains the original starter scene.
- Main scripts / systems (path -> job): `Assets/Check.cs` is an empty placeholder MonoBehaviour; gameplay systems are not implemented.
- Save data (what, where): TODO: confirm.
- Level / content data (format, where): TODO: confirm.

## Art, audio, assets
- Style: TODO: confirm.
- Asset sources + licences (own / CC0 / bought — proof where): TODO: confirm.
- Fonts: TODO: confirm.

## Monetization / purpose
- Earns by: The sellable product is the template kit; the published game is a free demo only. Store and pricing details: TODO: confirm.
- Store accounts / IDs location (never the secret values here): TODO: confirm.

## Decisions (dated, newest first)
- 2026-12-20 — Treat the template kit as the sellable product and the published game as a free demo; keep gameplay out of this project-setup task.

## Do not touch / known constraints
- Do not add gameplay as part of project registration. Keep Unity-generated folders and editor output out of source control.
- Unknown platforms, mechanics, content, and asset licensing must remain marked TODO until confirmed.

## How to run & test
- Open: Open this project with Unity 6000.5.0f1.
- Play: Open `Assets/_Project/Scenes/Main.unity` and enter Play Mode; gameplay behavior is not yet defined.
- Build: Target platforms and build configuration: TODO: confirm.

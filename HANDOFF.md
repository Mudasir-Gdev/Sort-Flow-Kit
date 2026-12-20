# HANDOFF.md — live state (update every task)

## Claim
- Active agent: none
- Active task: none
- Branch: agent/copilot-project-structure
- Started: 2026-12-20
- Last agent: Copilot
- Last commit: [Copilot] Project folders and Main scene (see git log)

## Done
- Registered the Unity project with `AGENTS.md`, `PROJECT.md`, `HANDOFF.md`, `.github/muse-instructions.md`, and a Unity `.gitignore`.
- Recorded confirmed project facts and marked unconfirmed details as TODO.
- Initialized Git on `main` and created the initial baseline commit.
- Created `Assets/_Project` folders for Scripts/Core, Gameplay, UI, Editor, Scenes, Prefabs, Sprites, Audio, and Tests.
- Created `Assets/_Project/Scenes/Main.unity` with a Canvas using Scale With Screen Size at 1080 x 1920 and an empty GameManager.

## Half-done
- None.

## Next (in order)
1. Confirm target platforms, exact gameplay rules, assets/licences, and intended roles for starter content.
2. Plan and implement gameplay in a separately scoped task.

## Known bugs / risks
- Gameplay is not implemented.
- Target platforms, content/licensing details, and product-store details remain TODO in `PROJECT.md`.

## How to test current state
- Open `Assets/_Project/Scenes/Main.unity`; confirm the Canvas has a CanvasScaler with Scale With Screen Size and a 1080 x 1920 reference resolution, and GameManager is empty.
- Unity Editor Console reported 0 errors and 0 warnings after verification; Play Mode was entered and stopped.
- The Console was cleared before task verification because it contained an earlier Unity Pipeline transport/server error and warning.

## Agent log (newest first)
- 2026-12-20 [Copilot] Project folders and Main scene — Folder scaffold and Main scene created; Console verified with no errors; Play Mode stopped.
- 2026-12-20 [Copilot] Project registration and baseline — docs and Unity ignore rules added; baseline committed on `main`.

# AGENTS.md — rules for every AI agent in this project

Applies to GitHub Copilot, OpenCode, Antigravity, Claude, and any future
agent. Owner: Mudasir (SteadySnail). Read `PROJECT.md` (what this is) and
`HANDOFF.md` (live state) before doing anything.

## Startup protocol — run before every task

1. Confirm the project root: folder containing `Assets/`, `Packages/`,
   `ProjectSettings/` (Unity) or `.git/`.
2. Read `PROJECT.md` and `HANDOFF.md` fully.
3. Run: `git branch --show-current`, `git status --short`,
   `git log --oneline -5`.
4. Decide handled status:
   - `HANDOFF.md` names another active agent AND there are uncommitted
     changes: STOP. Report who is handling it and what is unfinished.
     Do not edit, stash, or commit their work.
   - Uncommitted changes exist but no active agent is named: STOP and ask
     Mudasir whose work it is before editing.
   - Clean tree: you may claim the task.
5. Report a short project check: project, handled by, branch/status,
   last done, your planned task.
6. Claim it: set Active agent / task / branch / started in `HANDOFF.md`.
   Work on branch `agent/<agent>-<task>`. One agent editing at a time.

## Working rules

- Small, scoped tasks. List files you will create/change before editing.
- Unity work goes through Unity CLI / Pipeline MCP with the Editor open.
  Prefer CLI commands when you can run shell commands.
- No new packages, no downloaded assets/fonts, no paid services without
  Mudasir's approval. Check asset licences before anything ships.
- Never edit `Library/`, `Temp/`, `Logs/`, generated `.csproj`/`.sln`.
- Keep code simple and explain choices in plain words; Mudasir is
  learning Canvas UI, audio, and 3D by doing.
- Respect storage: this PC has tight disk space. No duplicate installs,
  no large downloads without asking.
- Secrets (ad IDs, API keys, passwords) never go in code, docs, or Git.

## Finish protocol — every task, even if you hit your limit

1. Test: recompile with no Console errors; enter Play Mode, verify the
   change, stop Play Mode. Report exactly what you checked.
2. Update `HANDOFF.md`: done, half-done, next, known bugs, how to test.
   Clear Active agent when the task is complete or handed over.
3. Commit on your branch: `[<agent>] <task summary>`.
   Do not merge to main; Mudasir reviews and merges.
4. Report: files changed, test result, commit hash, next step.

If you run out of quota mid-task, still do step 2 and commit work in
progress as `[<agent>] WIP: <task>` so the next agent can continue.

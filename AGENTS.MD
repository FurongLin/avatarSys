# AGENTS.MD

## Project Overview

This repository is a Unity project named `avatarSys`.

- Unity Editor version: `6000.3.8f1`
- Main game/application assets live under `Assets/`
- Project package declarations live in `Packages/manifest.json`
- Unity project settings live in `ProjectSettings/`
- Generated IDE/project files such as `*.csproj` and `*.slnx` are Unity-managed

The project currently uses packages including Unity AI Navigation, Animation Rigging,
Cinemachine, Input System, URP, Timeline, Visual Scripting, and VRM-related packages.

## Repository Layout

- `Assets/script/` - Runtime C# scripts.
- `Assets/Scenes/` - Unity scenes.
- `Assets/animation/` - Animation assets.
- `Assets/material/` - Materials.
- `Assets/preb/` - Prefabs.
- `Assets/Settings/` - Render pipeline and project asset settings.
- `Packages/` - Unity package manifest and lock data.
- `ProjectSettings/` - Unity editor/project configuration.

Avoid editing `Library/`, `Temp/`, `Logs/`, or generated `*.csproj` files unless the
task explicitly requires investigating generated state.

## Coding Guidelines

- Follow the existing Unity C# style used in nearby scripts.
- Keep MonoBehaviour logic focused and easy to inspect in the Unity Inspector.
- Prefer serialized fields or public fields only when Unity Inspector assignment is
  intended.
- Cache Unity components in `Awake` or `Start` when they are reused.
- Guard scene references before use when null references are plausible.
- Avoid broad refactors unless they directly support the requested change.
- Do not rename assets, scenes, prefabs, or serialized fields casually because Unity
  references can depend on exact names and serialized data.

## Unity-Specific Notes

- When adding or moving assets, preserve the matching `.meta` files.
- Do not manually edit Unity-generated files unless there is a specific reason.
- Prefer Unity package APIs already present in `Packages/manifest.json` over adding
  new dependencies.
- If a change touches navigation, animation, rigging, or VRM behavior, check the
  relevant scene/prefab wiring in the Unity Editor when possible.

## Verification

Use the narrowest verification that fits the change:

- For C# edits, check that scripts compile in Unity.
- For scene or prefab changes, open the affected scene/prefab and confirm serialized
  references remain valid.
- For package or settings changes, let Unity reimport and confirm there are no console
  errors.

If Unity cannot be run from the current environment, document the limitation and list
the files changed.

## Agent Workflow

- Read nearby files before editing.
- Keep changes scoped to the user's request.
- Do not revert user changes unless explicitly asked.
- Prefer `rg`/`rg --files` for searching.
- Use patch-based edits for manual file changes.
- Summarize completed work and verification status at the end.

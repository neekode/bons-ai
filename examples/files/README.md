# Files: organize music or pictures

## Purpose

Make a computer's files easier to find and maintain. Choose a music or picture
folder, understand how it is used, and plan a clearer structure. This example
contains placeholders rather than a real person's filenames or library.

## Capture the starting point

| Collection | Possible goal                         | What to establish first                                 |
| ---------- | ------------------------------------- | ------------------------------------------------------- |
| Music      | Browse by artist and album            | Current tags, playlists and library paths               |
| Pictures   | Separate originals, edits and exports | Current folders, metadata and editor/catalog references |

Ask for the chosen folder, the user's preferred way to find things and what
already works. Research existing file-manager or library features before custom
scripts. Better tags or a catalog view may solve the need without moving files.
Filenames and matching sizes alone do not prove duplicate content.

## Next

- [ ] Inventory one selected folder read-only, propose a naming/folder scheme
      with an exact before/after list, and choose a small trial for approval.

## Use the session commands

These are assistant requests; their shared meanings live in the
[workflow reference](../../docs/workflow.md#session-requests).

| Request                   | Use it here                                                                                  |
| ------------------------- | -------------------------------------------------------------------------------------------- |
| `context examples/files`  | Establish the goal, chosen folder and known layout; ask for missing inputs.                  |
| `discover examples/files` | Find existing tools for browsing, tagging, cataloging or reorganizing this collection.       |
| `trim <chosen-folder>`    | Propose consolidation, renames or moves with exact targets; apply nothing.                   |
| `advance examples/files`  | After approval of the exact changes, apply one small batch using the selected existing tool. |
| `check <chosen-folder>`   | Verify the intended structure, file access and affected library/catalog references.          |
| `status examples/files`   | Summarize the result and one next action.                                                    |

Replace `<chosen-folder>` with the folder you selected. A proposal is not permission
to reorganize the entire computer. Keep originals, useful metadata and references
intact; review any deletion separately from simple moves.

## Start here

> Read this project's AGENTS.md and README. Context for examples/files: help me
> organize music or pictures. Ask which folder I want to work on and how I want
> to find things. Inspect only the selected scope, then use discover and trim
> to propose an approach before changing files.

**Useful result:** a maintainable structure and a verified small trial, with the
accepted result and next step kept here when the user requests recording.

## Try it over two visits

1. **First visit:** choose a folder and outcome, such as reviewing a picture
   organization plan. Select its task after checking capacity, then request a
   read-only inventory and proposal. Ask the agent to name the task and record
   the scope, proposal and next action here. Note its ID where available and
   exit normally.
2. **Second visit:** resume the same task and ask for `context`. Confirm today's
   folder, files and next action; check that task identity and archive status stay
   unchanged. Finish the review or explicitly approve a small trial before changing
   files. On acceptance, record the result and check owned background work before
   the final handoff and archiving.

Archive and restore once; confirm history, dependencies and any child tasks, then
archive again if complete. Use [Codex controls](../../docs/tools.md#continue-and-close-a-codex-task)
or verify your CLI's equivalent.

**Success check:** you recover the same continuing task and explain its next step.
Complete the learner checkpoint below; acceptance remains in the
[template queue](../../now.md).

**Learner checkpoint:** explain why the proposed structure fits how you find
music or pictures. After an approved trial, open one file and verify an affected
playlist or catalog reference yourself. Identify what evidence justifies any
proposed duplicate removal.

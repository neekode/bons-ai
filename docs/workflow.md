# Workflow reference

## Session requests

Type these inside an assistant conversation, with the project and desired outcome.
They are ordinary prompts, not installed shell programs or vendor slash commands.
Read the root [agreement](../AGENTS.md) and selected project instructions first.

| Request    | Meaning                                                                                            |
| ---------- | -------------------------------------------------------------------------------------------------- |
| `context`  | Inspect current guidance, continuing task and work; explain the objective, progress and next action. |
| `status`   | Give a brief snapshot and one next action.                                                         |
| `discover` | Research existing capabilities and propose a suitable approach. No installation.                   |
| `check`    | Review requirements and evidence using permitted read-only checks. Report findings.                |
| `advance`  | Complete the named, authorized slice, verify it and update its existing work home as useful.       |
| `trim`     | Propose removal, consolidation or cache relocation; apply only after approval of the reviewed set. |

`context`, `status`, `discover` and `check` are read-only. Normal requests such as
"update the docs" or "draft a commit message" work without additional vocabulary.
A task request does not grant unrelated Git, account, publication or device actions.

### Evolve your commands

When a request repeats, refine a command or add one with your assistant. Define
its outcome, whether it inspects or changes things, and a success check. Keep
shared meanings here and project variations in their AGENTS.md. Try a small task,
revise unclear instructions and retire unused commands.

## Learn by checking

A useful assignment names the target, desired outcome, limits and evidence of
success. When learning a new tool or task, try:

> Work through <project> with me. Explain why the chosen existing tool fits,
> point to the evidence behind one important decision, and give me one small
> step to perform or verify myself. Keep explanations brief and continue with
> already-authorized work.

At a natural stopping point, explain one choice in your own words and repeat one
check. If a result is unclear, ask what evidence would distinguish the options.
Use each example's learner checkpoint as self-assessment. Keep accepted results
in its existing home when recording is requested.

## Working together

An AI model generates the assistant's responses. Tools use different names; here:

| Term | Meaning |
| --- | --- |
| Project | The work and its files, rules and existing queue or README |
| Outcome | A bounded result with a scope, next action and acceptance check |
| Saved task | A conversation tied to that outcome; some tools call it a thread or session |
| Agent | The assistant carrying out an assignment, using a model and tools |
| Client | The terminal, app or editor view through which you access a task |

Project files own durable results and current work; the selected tool owns saved
conversation history and runtime status. Several client views may access one task.
A closed window therefore does not establish that its outcome is complete.
Multi-CLI means using different command-line programs; their histories may be separate.

Start with one agent; another can review completed work. For parallel work, give
writers distinct targets and outcomes, with one owner reviewing shared changes.
Keep overlapping edits and Git operations sequential, or use
[Git worktrees](https://git-scm.com/docs/git-worktree) after choosing a committed
starting point and branches.

Where delegation is supported, assign bounded work and supply the context each
worker needs. Separate clients need explicit assignments; shared files do not
mean shared conversation context.

### Task continuity and closeout

Establish the outcome, scope and acceptance in the existing work home, then inspect
the native working-task list. Match project and outcome, accounting for moved
checkouts and worktrees; a similar title alone is insufficient. For authorized work:

| Lookup result | Next action |
| --- | --- |
| One clear continuing outcome | Resume its existing task by ID where supported |
| Several possible matches | Offer a choice with names, status and next actions |
| No match after a complete lookup | Check capacity, then create a named task if requested or agreed |
| Incomplete or unavailable inventory | Report what is unknown; resolve it or get explicit direction before creating another task |

Read-only `context` and `status` report the match and capacity without renaming,
resuming, messaging or archiving tasks. On resume, confirm today's directory,
checkout, changed files, scope and effective tools. Saved history does not prove
current state or expand authority. Use compaction when useful for a long continuing task.

Start with one task per project. Three unarchived primary tasks is a useful routine
limit; allow up to five for explicitly separated parallel work. Waiting and unloaded
tasks count; duplicate views and automatic safety reviews do not. Subdirectories
and worktrees do not add allowances. Adapt these defaults to the project; they are
workflow limits unless the selected client demonstrably enforces them.

| Disposition | What to retain and do |
| --- | --- |
| Continue or pause briefly | Keep the same task and a clear next action; exit its client normally if needed |
| Long wait | Record the dependency and resumption condition in the existing owner, then archive when closeout is authorized |
| Complete | Verify the selected outcome, reconcile useful results, release only finished/cancelled owned background work and archive after the final handoff |

The person accepts the outcome; the agent maintains its work home and prepares
closeout. A completed turn does not prove scope completion, and archival does not
prove process release. Verify native archive/restore behavior, including children,
before bulk operations. Keep transcripts with their tool. Deletion and publication
retain separate scope.

For a selected Codex installation, see [native task controls](tools.md#continue-and-close-a-codex-task).
For another CLI, verify its equivalent behavior rather than assuming Codex syntax.

## Add your projects

Add a folder for your own project with a short README naming its goal, current
work and next step. Its AGENTS.md links to the shared agreement and adds any
project-specific constraints. Keep an existing task list or product plan when
it already serves that purpose.

Bundled examples are ordinary tracked folders. Independent Git checkouts can live
under ignored `repos/<project>` and keep their own history, configuration and tasks.
Clone into an unused location; do not clone over existing work. Use **File > Add
Folder to Workspace** in VS Code if you want a combined view. Other editors work.

For a child at `repos/my-project`, its AGENTS.md should link to `../../AGENTS.md`,
name its purpose and current work home, and list domain constraints and real checks.
Configure automatic loading only for the chosen tool, as described in
[tool setup](tools.md#shared-instructions). Verify loading and update the shared
path if a checkout or worktree moves. Use an existing task home,
with Next / Backlog / Waiting where helpful and empty sections omitted.

Submodules are optional when you need shared remote URLs and pinned revisions.
Review each remote and committed state first; do not bulk-register dirty projects.
Keep editor-local state, credentials and private inventories out of published content.
Ignore rules do not remove files already staged or tracked.

## Make it yours

Use the examples that help and adapt the structure as your projects grow.
Keep original inputs and deliberate assets with their owners; use ignored
`cache/` for reproducible material when useful.
Cache is neither a backup nor deletion authority.

[GitHub templates](https://docs.github.com/en/repositories/creating-and-managing-repositories/creating-a-repository-from-a-template)
create independent repositories; later updates require review. If you want your
own GitHub repository, use **Use this template**, then clone that repository.
Record the source release if you need to review future template updates.

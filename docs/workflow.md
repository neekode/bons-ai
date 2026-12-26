# Workflow reference

**Find the project → match the outcome → work and verify → leave a handoff.**
The [workspace map](workspace.md) locates the project. Its README or queue
is the work home. It should tell you enough to pick up a task without
the chat. When available, the saved thread adds the working details.

## Session requests

Session commands are short requests you type in the agent's chat. Have it
read the [shared agreement](../AGENTS.md) first. No plugin is needed.

- **Starting out?** `init new root [your project name]` begins with a
  [privacy choice](workspace.md#privacy-first), then asks about the project.
  Use `init` alone to preview setup.
- **Coming back?** Use `context` to catch up, `advance` to take one step
  and `check` to review the result.
- **Need a limit?** Say it in the same message. Try `check Files against
  the proposed layout, no moves`.

| Request | What to expect | Scope |
| --- | --- | --- |
| `init` | [Preview setup](workspace.md#initialize). Use `init new root` to start here, `init adopt` for an existing project or `init reopen` to check a workspace. | Preview and reopen are read-only. Changes to analytics require a choice. |
| `context` | Recover the objective, current owner, matching thread, evidence, uncertainties and next action. | Read-only |
| `status` | Give a short snapshot from current evidence and exactly one next action. | Read-only |
| `discuss` | Explore the decision, ask focused questions and keep proposals distinct from decisions. | Read-only |
| `check` | Compare requirements with available evidence. Identify failures, missing proof and readiness. | Read-only |
| `feedback` | Rank useful improvements and explain their tradeoffs. | Read-only |
| `diagnose` | Separate observations from possible causes and suggest a distinguishing check. | Read-only |
| `discover` | Compare existing capabilities and recommend one useful next step, if warranted. | Read-only |
| `trim` | Propose a [specific reduction](#trim) with keepers, dependencies, risks and recovery. | Read-only |
| `msg` | Review the intended diff and draft a commit message, flagging mixed scope or staging. | Read-only |
| `docs` | Reconcile changed facts and links in their existing homes. | Scoped documentation |
| `learn` | Retain a reusable lesson, why it applies and when to reconsider it. | Scoped documentation |
| `advance` | Complete one authorized step toward the outcome, check it and update the handoff. | Scoped execution |
| `scan` | Review the named area and its consumers. Repair evidenced defects within the given limits and recheck. | Scoped execution |
| `finalize` | Review the whole change, update relevant docs, propose any cleanup and a commit message. Say what is ready, what still needs checking and whether the thread should stay open. | Review and scoped documentation |

Read-only requests leave files, settings and task state unchanged. Inspect a
check's effects before running it. A build, installation, live trial or data
change needs appropriate scope. `check and docs` permits updating documentation
after review. `finalize` alone leaves staging, commits, publication and
archival untouched. When combining requests, carry constraints through every
step. A project's narrower limits still apply.

### Evolve your commands

For a repeated request, define what it takes, what it may change and how to
verify the result. Test it against a small example. Keep shared meanings here
and local variations in project guidance. Retire unused shortcuts when they
stop earning their place.

### Check the same project across tools

> Check workspace sync for Seed library. Compare the map, actual folder,
> Git checkout and saved thread. Leave files and sessions unchanged.

This is a read-only `check`. Start with the project ID and intended outcome.
Compare only the tools in use.

| Check | Evidence |
| --- | --- |
| Project | Follow the map to the working directory, shared and local rules and current handoff. |
| Source | Verify the [actual Git root](workspace.md#independent-repositories), branch and pending changes. A folder can also be local files only. |
| Client | Compare a launcher or editor's configured path with the directory the agent actually reports. Check which instructions loaded. |
| Conversation | Match the outcome and source. Check previous locations after a move. Report [ambiguous or incomplete history](#task-continuity-and-closeout). |

Report what agrees, what differs and what you couldn't inspect. A saved
shortcut can still point to an old folder. A correct remote URL can coexist
with an old local name. Neither observation requires moving the project.
Leave Git pulls, copying files, session changes and messages to other
people or agents for explicit requests.

## Context for one outcome

A long thread can carry forward an old plan and miss a new constraint.
Watch for scope drift when the next action goes beyond the agreed job.
For example, during a review, point out the broken link and suggest a fix.
Wait for an editing request before changing it.

Use `context` to get back on track. Start with the smallest set of files
that lets you answer the question.

1. **Locate.** Match the workspace and Node IDs. Resolve the actual source,
   working directory and Git root. Check for local changes and other writers.
2. **Read.** Follow shared, project and applicable local guidance, then the
   current work home. Read the relevant source, constraints and evidence.
   Follow links only where needed. Skip unrelated projects, private material,
   old logs and generated output.
3. **Reconcile.** Compare saved claims with the current files and available
   tools. Mark outdated facts and missing evidence. Match the continuing
   [thread](#task-continuity-and-closeout) without changing it during review.
4. **Return.** Explain the outcome and why it matters, what is verified, what
   is blocked or unknown, who owns it and one useful next action. Name the
   acceptance check. Expand only where a decision needs more evidence.

For instance, `context Files` might return this after the
[practice review](../examples/files/README.md#try-it-over-two-visits).

> The Files project is reviewing a picture layout. The three fictional
> entries keep their roles, but the album still points to the old export.
> No files moved. Next, update the proposed album target and check it against
> the proposed export. The owner can then decide whether to try a real batch.

## Living documentation

Organize the working set around the subject that will still matter tomorrow.
These responsibilities can share a README or live in existing project tools.

| Responsibility | Best home | When to change it |
| --- | --- | --- |
| Guide | README or operating guide | A route, decision, owner or procedure changes. |
| Brief | Existing requirements or preferences | A constraint or intended outcome changes. |
| Current state | Actual source, catalog, design or native artifact | The work itself changes. Refer to it directly. |
| Review | Relevant test, decision or handoff | Evidence settles a question or changes a risk. |
| Next action | One existing queue or project home | The priority, blocker, owner or acceptance condition changes. |

A handoff can be a few lines. Include the outcome and owner, approved scope,
current evidence and its limits, next step or dependency, and how to accept it.
Use **Next / Backlog / Waiting** only when useful. Record a waiting condition
with the event that unlocks it. Once the result lives in the right place,
remove the completed queue item. Keep accepted work closed.

For example, a handoff can change from “Choose a way to count available seed
packets” to “Use the catalog's availability field. Three sample loans reconcile.
The librarian will check the first return before adoption.” Replace the old
next step. Keep the actual counts in the catalog. Add a separate document only
when a distinct reader or repeated task needs it.

Conversation is for exploration. When recording is requested, update the
relevant owner in place. Promote a recurring lesson from a task to its project
guidance, then to shared guidance only if it applies across projects. Keep the
reason and limits. Link to one owner instead of copying the rule everywhere.
Git records committed history. Uncommitted work still needs protection.

### Trim

Start with a proposal for the named scope. Compare the maintained result with
nearby files, folders, generated output and consumers. Identify why clutter
returns, for example a tool that creates a new report on every run.

- For each candidate, name the exact action, keeper or destination, useful
  content to reconcile, affected readers, recovery or rebuild method and risk.
  Leave uncertain items for review. A move alone frees no storage.
- Keep maintained source, deliberate assets and guidance in their owning
  repositories. Use `.scratch/<task>/` for bounded temporary output and
  `cache/` for reusable, reproducible processing material. Name the owner and
  retirement condition. Preserve originals, unsaved edits, saves and recovery
  holds regardless of folder name.
- Apply only the approved set. Recheck targets, links and other writers first.
  Consolidate useful material, verify consumers and recovery, then retire the
  approved excess. Reopen the result without scratch and check that repeating
  unchanged work adds no new retained copies. Keep findings in the work home.

## Working together

A **role** is a responsibility. An **agent** can take a role for a bounded
**assignment**. The **thread** is the saved conversation about an outcome.
The **client** is the app, terminal or editor used to reach it. An agent can
have one home and work at several Nodes. Reassigning a task changes ownership
only. It never sends a message, moves a thread or grants access.

Start with one agent. For a handoff, give the recipient the outcome, source,
allowed files or resources, constraints, check and stopping condition. Return
the finding, evidence, uncertainty and next owner. Keep the authoritative task
in one place. Share only the context needed by the recipient.

For parallel work, agree a small limit and give each writer a distinct target.
Coordinate shared files, Git indexes, build output and live applications.
Use sequential review or [Git worktrees](https://git-scm.com/docs/git-worktree)
from a known revision when isolation helps. A new view or worktree does not
expand an assignment. For a human editing turn, wait for handoff and recheck
unsaved changes before continuing.

### Task continuity and closeout

Match **workspace + project + outcome** against the current work home and the
selected client's native task list. Check prior paths, worktrees, account and
host when relevant. Similar titles or a recent timestamp are weak evidence.
Keep exact thread IDs and transcripts in their native, private home.

| Lookup | During authorized work |
| --- | --- |
| One clear match | Confirm its identity and resume that thread where supported. |
| Several plausible matches | Show distinguishing names, progress and next actions. Let the owner select. |
| No match after a complete lookup | Check capacity and open a named thread for the requested new outcome. |
| History unavailable, partial or on a different provider | Report continuity and capacity as unknown. Recover context from the project. Get direction before starting a replacement. |

During read-only review, report the match and available capacity without
resuming, renaming, messaging or archiving. On return, verify today's directory,
branch, active edits, tools and scope. Reuse still-valid decisions. A client
with no native history can continue from the handoff when requested. Label
this a fresh conversation. Do not manufacture a thread registry.

Start with one primary task per project. A useful working limit is three
unarchived primary tasks routinely, up to five for agreed parallel work with
an end condition. Waiting and unloaded tasks count. Extra views and automatic
reviews do not. Delegated work shares its parent's budget. These are adjustable
working agreements. Verify any enforcement separately in the chosen client.

| Disposition | Handoff |
| --- | --- |
| Continue or pause briefly | Keep the same thread and one next action. Compact long history if supported. |
| Wait on a dependency | Record what will unblock the work and who can resume it. Consider archival for a long wait. |
| Complete | Verify the outcome, reconcile the result with the work home and identify any remaining human acceptance. |

Collect delegated results. Release only finished or deliberately cancelled
background work owned by this assignment. Deliver the handoff before an
authorized archive action that could stop the session. Verify archive and
restore behavior, including children. Closing a window, ending a turn and
releasing a process are separate events. Transcript deletion requires its own
explicit scope. See [native controls](tools.md#continue-and-close-a-codex-task).

## Learn by checking

> Work through this project with me. Explain why the chosen tool fits, show
> the evidence for one important decision and give me a small check I can
> repeat myself. Keep going with the authorized work.

Describe the decision in your own words and repeat the check. Distinguish
what the files show, what ran successfully and what a person still needs to
accept. A configured integration still needs a representative operation.

## Make the workflow your own

Pick a real outcome and try a second visit from the files alone. A person
or a different client should be able to answer these questions.

- **Scope.** Which project, source and rules apply? What still needs a decision?
- **Evidence.** Can I repeat the last check? If the notes disagree with
  the source, which claim needs correcting?
- **Continuity.** What can I do next without the old chat, an editor
  launch configuration or access to another person's account?
- **Control.** Which data stays local, which provider receives context,
  and what can I take with me if I change tools?

Use the first missing answer to improve one existing file. Try `discover`
to find an existing capability, `discuss` to weigh a change and `learn` to
keep a tested lesson. For example, when two catalog projects share a name,
save their distinct IDs and directories in the map. Keep the reason in the
guide if someone might otherwise repeat the mistake. Test both choices
again. A new visit should need less explanation.

## Using bons-ai in a private project

Start with a [separate local copy](../QUICK-SETUP.md#get-your-copy).
The [MIT license](../LICENSE) allows commercial and private use. Keep the
notice with reused material. Your own code and designs can have different
terms. Check the licenses of any other components you use or distribute.

- **Choose what travels.** Keep the instructions, map and handoff with
  their intended readers. Even a project name, path or next step can reveal
  work in progress. Check who can read the Git remote and any synced folder.
- **Keep access separate.** A private repository still needs a review of
  what goes to [models and connected tools](tools.md#privacy-before-first-chat).
  For sensitive work, try the workflow by hand first.
- **Take updates deliberately.** Record the starting revision when useful.
  Compare a proposed change with local rules. Bring over the part you need,
  keep required notices and repeat a project check. Avoid connecting a
  private project to a public push destination.

### Share a reproducible example

Use a clean copy of the public template. Recreate the behavior with fictional
data. Leave out product source, artwork, real paths, screenshots, transcripts
and customer details. A report can be this small.

> I gave two projects the same name and connected only one checkout.
> I asked for the other project by ID. I expected the agent to report the
> missing checkout. It opened the first project instead.

This is a fictional bug report. A useful fix would make the missing source
visible and leave the other project alone. Include the command, version and
check when relevant. [Review everything you plan to share](../now.md#check-the-template),
including any commits in a proposed branch. Deleting something from the
latest version can leave it in earlier commits.

## Add your projects

Use [initialization](workspace.md#initialize) for a fresh or existing project.
A [GitHub template](https://docs.github.com/en/repositories/creating-and-managing-repositories/creating-a-repository-from-a-template)
can start an independent repository. Record the starting revision if useful.
Review later template changes against local guidance before adopting them.
Keep each project's instructions usable in its own checkout and verify
[shared instruction loading](tools.md#shared-instructions) in your chosen tool.

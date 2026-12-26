# Workspace model

Start with one project (a **Node**). Its entry in `workspace.json` tells
the agent where to work. The project's `AGENTS.md` sets local limits. Its
README or queue (the **work home**) holds the current goal, evidence and
next step. You can change editors or start a fresh chat and still find
all three.

## Initialize

[Browser Quick Start](../QUICK-SETUP.md#browser-quick-start) prepares a ZIP.
[Windows Quick Start](../QUICK-SETUP.md#windows-quick-start) creates a new
folder directly. Both work offline and use the same name for the workspace
and its first project. Both include the starter, the [three files](#set-up-the-project)
and shortcuts at the top of the root README. Neither creates a Git repository.
On a return visit, use the existing map. Ask about any missing goal or
boundary before doing new work. [Review privacy](tools.md#privacy-before-first-chat)
when introducing an agent.

`init new root [your project name]` starts a short conversation with the
agent. The [CLI guide](../QUICK-SETUP.md#start-a-cli-agent) shows where to
type it. For example, `init new root Garden Club` uses the current starter
folder as the workspace root and keeps **Garden Club** as the name. Treat
the name as a label, never as a path or a command.

### Before asking questions

Read the root [agreement](../AGENTS.md). Check just enough local information
to identify the selected folder, client and existing setup. Leave private
project material alone. Use this folder as it stands.

- **Returning to the same project?** Match the workspace, directory and
  intended project. A name alone can match more than one. If the setup
  matches, give `context` without rewriting files or repeating questions.
- **Partly set up?** Preserve the existing IDs and files. Fill in only
  missing pieces with a clear destination and agreed contents. If the
  map is unreadable, the path is taken or two projects could match, explain
  the conflict and ask before changing anything.
- **Fresh copy?** Keep [the example map](../workspace.example.json), starter
  README and template queue separate from the person's work.

### Privacy first

On first setup or adoption, ask before collecting project details. Reuse a
known choice for the same client. Offer a fresh review when clients change.

> Would you like me to turn off all optional analytics and diagnostic
> uploads this client lets you control? Cloud requests still reach your
> provider. I can show the settings first or leave them alone.

| Answer | What the agent does |
| --- | --- |
| Yes | Use the [client's documented controls](tools.md#turn-off-optional-analytics). Explain the scope and side effects. Apply agreed local changes. Confirm any wider impact before changing user-wide or account settings. |
| Show me first | List the available options, impact and how to undo them. Wait for a choice before editing settings. |
| No, skip or no answer | Continue setup with existing settings. Never turn anything back on. |

Keep the choice and configuration out of the shared workspace. Respect
managed policies. Report what changed, what stayed on and what you could
not verify. Don't stall project setup on an unavailable switch. With
`init` alone or `init reopen`, offer a review without changing anything.

### Ask only what is missing

Check relevant guidance, work homes and any Git changes. Ask for the project
name if it's missing or still a placeholder. Ask only unanswered questions,
one at a time or together in a short list. Accept a single reply.

1. **Purpose.** “What are you making, and who is it for?”
2. **First result.** “What would you like to get done first? How will you know it worked?”
3. **Boundaries.** “Are we starting fresh or using existing files? What should I leave alone or ask about first?”

If the person is unsure, suggest one small, checkable first step. Resolve
unclear permissions before writing. For private work, check the intended
audience of the destination before recording real details. A public fork
or shared folder calls for a [separate private copy](workflow.md#using-bons-ai-in-a-private-project)
or fictional data. A private remote alone cannot control what an agent sends.
If the work already exists, use the adoption path below for the selected
source. Avoid creating a second project beside it.

### Set up the project

Once the answers establish the scope, the agent handles the following steps.
There is no need to ask the person to design a folder tree or edit JSON.

1. **Name the project.** Use the supplied name for the workspace and first
   Node unless the person names a distinct project inside it. Choose a
   short, unused [ID](#reading-the-map) and verify the destination is inside
   this root. Check for existing files, links and nested repositories before
   writing. Keep the ID on return.
2. **Create three files** for a fresh project. Keep the starter and existing
   project files intact.

   | File | What to put there |
   | --- | --- |
   | `workspace.json` | The [one-project map](#example-map) with the chosen IDs, names and relative paths. |
   | `projects/<id>/AGENTS.md` | Links to the shared agreement and project README, local limits and a check the agent can repeat. |
   | `projects/<id>/README.md` | Purpose, audience, first result, how to verify it and one next action. |

3. **Read it back.** Follow the map to both project files. Compare them
   with the answers and [check the route](#check-a-map). Report any missing
   evidence. Give the person a link to their README, a one-line summary of
   the limits and a useful prompt for the next visit, such as `context Seed library`.

Setup ends here. Wait for the person to start the first task. Leave logins,
credentials and settings outside the agreed privacy changes alone. No new
Git repository, staging, commit or publication is needed. Git can track
these files.
[Keep private work out of public forks](../QUICK-SETUP.md#get-your-copy).

### Other ways to start

| Request | What the agent does |
| --- | --- |
| `init` or “plan only” | Preview the location, proposed files and outstanding questions. Make no changes. |
| `init new` with an explicit destination | Use the same setup conversation in the selected starter copy. Ask if the intended location is unclear. |
| `init adopt` | Find the existing project and its README or queue. Add only a missing route to the map, creating it if needed. Leave the source files and Git history intact. |
| `init reopen` | Read the existing map and check the selected sources. Report missing bindings and the next action without changing files or threads. Never replace an unavailable workspace. |

For adoption, use the source's existing guidance. Report missing instructions
and ask which file to use if there is no clear work home. A directory already
in the workspace can share its root. For an [independent repository](#independent-repositories),
verify the checkout and bind its location locally. Never create a substitute
for a missing source.

### Example map

In the [Garden Club conversation](../QUICK-SETUP.md#start-a-new-project),
the owner names the seed library as the first project. The agent chooses
`seeds` for its ID and creates this `workspace.json` at the root.

```json
{
  "formatVersion": 1,
  "id": "garden-club",
  "name": "Garden Club",
  "roots": [{ "id": "main", "path": "." }],
  "places": [
    {
      "id": "seeds",
      "kind": "node",
      "name": "Seed library",
      "root": "main",
      "path": "projects/seeds",
      "work": "README.md"
    }
  ]
}
```

A useful first line in the project instructions is
`Read [the shared agreement](../../AGENTS.md) and [current work](README.md).`
Add the local limits and check. For example, use fictional data, keep member
details out of the files and count the packets after a loan.

The initial `projects/seeds/README.md` could be this short.

> **Seed library** helps Garden Club volunteers track available packets.
>
> - Lend one of three fictional packets and verify two remain.
> - Next, try the sample loan in this README.

[Follow the loan through a second visit](../QUICK-SETUP.md#try-one-task-and-come-back).

## Grow from one Node

A **Node** is a project you expect to return to. Start there. Group related
Nodes in a **Zone** when they share a subject or rules. Add a **Sector** when
several areas need a common owner or navigation. A full path reads
**Workspace → Sector → Zone → Node**. A Node can also sit directly in the
workspace. A one-off assignment lives in the Node's existing work list.

For example, start a seed library. When lending tools becomes recurring work,
group both projects under Garden. Later, Garden and Kitchen might share a
Household Sector. Changing this grouping leaves the seed files, Git history
and open work in place.

Here is one possible directory layout after starting that first Node.
Add the optional directories only when they have a use.

```text
garden-club/
├── AGENTS.md                 Shared working agreement
├── workspace.json            Membership and routes
├── projects/seeds/           Seed library Node in the parent repository
│   ├── AGENTS.md             Local constraints and checks
│   └── README.md             Goal, decision and next action
├── repos/catalog/            Optional independent Git checkout
└── cache/                    Optional rebuildable material
```

The map can show Household → Garden → Seed library while the primary
directory remains `projects/seeds`. Changing a group does not move files.

### How rules travel

Read the workspace agreement, then any shared guides from Sector to Zone,
then the local instructions along the project path. Use the project's
README or queue to find today's task. Read the other projects only when
the task calls for them.

For example, the [practice map](../workspace.example.json) points to the
[shared limits](../examples/README.md#shared-limits) for all examples.
[Files](../examples/files/AGENTS.md) adds rules about originals and album
references. A new Files task inherits both. Keep each rule where it applies
and link to it. Raise conflicting instructions before taking the disputed
action. A guide describes constraints and never grants additional access.

### What stays the same

| Relationship | What stays stable | What can change |
| --- | --- | --- |
| Workspace and place | Workspace ID and place ID | Display name, grouping, order and location on disk |
| Node and source | One primary working directory and one current work home at a time | The repository, path or linked references after a reviewed move |
| Agent and role | An optional named agent has an ID and one home | Work links, responsibilities and the person or agent assigned to a task |
| Outcome and thread | The project, intended result and acceptance check identify continuing work | Client, model, machine and availability of the native thread |

IDs belong to a workspace. Two workspaces can each have a project called
Garden. Keep IDs through a rename or regrouping. Give an independent copy a
new workspace ID and review every binding. A second checkout of the **same**
workspace keeps its ID. Verify which copy and revision you have before writing.

### Reading the map

- Start with [map v1](standard.md#map-v1). New maps declare `"formatVersion": 1`.
  Leave older unversioned maps intact. Hold any other version for review
  before following its routes. Preserve unfamiliar fields when editing.
- Use stable IDs such as `seed-library` with lowercase letters, digits and
  single hyphens between words. Resolve by ID within a collection. Names
  can repeat. Pick directory names that work on all target platforms.
- `roots` identifies source locations. One entry has `path` set to `.`, the
  directory containing the map. Other entries identify independent Git
  checkouts. Use portable paths with forward slashes. Keep absolute paths,
  credentials and machine-specific choices local.
- `places` contains `sector`, `zone` and `node` entries. Each has an ID and
  name. An optional `parent` names one higher group. A Sector is top level,
  a Zone can belong to a Sector, and a Node can belong to either group.
- A Sector or Zone can point to an existing file in the workspace using
  `guide`, relative to the map. Leave it out when the group only helps
  navigation. Follow these links explicitly, even if a client loads
  directory instructions automatically.
- For a Node, resolve `root` → `path` within that root → `work` within that
  directory. Use `.` to work at a root. Read the applicable AGENTS.md files
  along the route. Link additional sources or live resources from the work
  home with their owners and access limits. A link never expands the task.
- Optional `agents` name reusable collaborators. Each has an ID, name, one
  `home` place and optional `links` to Nodes. In the example, Curator can
  help with Files and Magic. Assigning Curator a review requires a specific
  outcome. The map contains no model credentials, native sessions or jobs.

### Change the map when the work changes

Add a Node when a subject needs its own recurring handoff. For a new task
in the same project, use the existing queue. Add groups for navigation,
roles for responsibilities and repositories for independent history or
access. You can make any one of these changes on its own.

For a rename, keep the ID and update its name. For a regrouping, change the
parent. For an actual source move, check writers, recovery and consumers
first. Update the route, links, instruction pointers and any chosen editor
launcher together. Verify the new directory using the old ID. Finishing
a task leaves the Node available. Review retirement separately through
[trim](workflow.md#trim).

## Independent repositories

A directory inside the parent normally shares its branch and index. Split a
repository when it needs independent history, access or delivery. The parent
tracks membership and shared guidance. Each child tracks its own sources,
local rules and results. Several Nodes can use one root or working directory.

For an optional checkout in the ignored `repos/` directory, add
`{ "id": "catalog", "path": "repos/catalog", "optional": true }` to `roots`.
A Node using that repository's top-level README has `root` set to `catalog`,
`path` to `.` and `work` to `README.md`. For an existing checkout elsewhere,
omit the root's `path` and select its location locally on each device.
Keep the source owner, reviewed remote and any required revision in an
appropriate project guide. Never include credentials in a remote URL.

Check each selected root separately. From its directory, run these read-only
commands. A ZIP without Git history can still use the file workflow.

```sh
git rev-parse --show-toplevel
git --no-optional-locks status --short --branch
git diff --stat
git diff --cached --stat
```

Compare the reported top level with the intended root. Check the remote
owner and revision locally when relevant. Coordinate writers that share an
index. Review each proposed commit by root, branch, paths, purpose, evidence
and remaining risk. Preserve unrelated staging. Commit, push and publication
each follow their own scope. A combined editor view cannot synchronize them.

A parent clone contains its tracked files. Reconnect required checkouts
before working on projects that depend on them. Use new destinations for
fresh clones. Use [submodules](https://git-scm.com/docs/gitsubmodules) only
when the parent needs shared URLs and pinned child revisions. Review the
child revision and its availability before updating a parent pin.

## Move or reopen a workspace

| Treatment | What belongs here |
| --- | --- |
| Carry | Reviewed map, guidance, maintained files and approved changes from **each** owning repository. Check uncommitted and ignored work separately. |
| Reconnect | Independently selected checkouts, private data sources, provider access and approved tool connections. Recheck identity and permissions locally. |
| Rebuild | Reproducible dependencies, indexes and cache, using the owner's instructions when needed. |
| Keep private | Secrets, local bindings, personal originals, application settings, native conversations and drafts. Use the owner's recovery process where needed. |
| Hold for review | Unique files, saves, uncertain cache contents, unresolved changes and rollback material until their owner verifies recovery. |

Run `init reopen` on the destination. Compare IDs, source owners, actual roots,
revision and pending work. [Check the project across tools](workflow.md#check-the-same-project-across-tools).
Verify a representative file and repeat one project check. Try a missing
optional checkout and a same-named project. The right
Node should remain identifiable without silently switching folders. Keep the
previous working copy until recovery is demonstrated.

A new device may have no matching native session. Follow the
[thread lookup rules](workflow.md#task-continuity-and-closeout). The project
handoff should still be enough to explain the next step offline.

## Check a map

Use the optional [read-only checker](../tools/check.mjs) with Node.js 24.4+.
With just the map, try `node tools/check.mjs --map-only workspace.json`.
It checks structure, references and spelling conflicts without Git or
accessing the mapped directories. A passing result leaves file access unknown.

For actual routes, add Git. Run the first command from the starter. Use
the second after creating your map. The third binds an external root for
one check.

```sh
node tools/check.mjs workspace.example.json
node tools/check.mjs workspace.json
node tools/check.mjs workspace.json catalog=../catalog
```

The workspace needs a root AGENTS.md. Missing instructions in an adopted
checkout or project trigger a warning. The checker validates IDs, hierarchy,
group guides, agent links, work homes and Git top levels. It rejects
symlinks and unexpected Git boundaries along project routes. If an optional
checkout is missing, it lists each affected project by ID. A result like
`Checked 1/2 Node routes` only covers the available project. Never use a
same-name project as a substitute.

For an external checkout, supply `id=path` relative to the terminal or use
an absolute path. Quote the entire argument if it contains spaces. An
explicit binding to a missing checkout fails, even for an optional root.

The checker reads no native history and contacts no remote. Verify repository
identity, permissions and actual instruction loading separately. Inspect
the same routes manually if Node.js or Git is unavailable.

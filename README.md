# AI Workspace Starter Kit

A small template for learning to work with AI assistants through the command
line: organize projects, keep useful context and connect existing tools.

**Start with [QUICK-SETUP.md](QUICK-SETUP.md): launch one AI CLI in your workspace,
then try an example.**

## The workflow

**Choose an outcome → find or create its task → work and verify → update its
existing work home → pause or close.**

Resume a continuing outcome before starting another task. Project files hold the
goal, current state and acceptance; the saved conversation holds working context.
A terminal or editor window is a way to access that task. See the
[task lifecycle](docs/workflow.md#task-continuity-and-closeout).

Research existing applications, MCPs, packages, scripts and integrations before
building. Reuse or configure a suitable tool, then verify its result. See
[tools and integrations](docs/tools.md).

## Starter session commands

Start with `context`, `status`, `discover`, `check`, `advance` and `trim`.
After the assistant reads AGENTS.md, try **`context for the Files example`**.
These are conversational shortcuts, not terminal commands. The
[reference](docs/workflow.md#session-requests) defines them and explains how to
adapt this boilerplate as your workflow grows.

## Why organize it this way?

**Governance** is the working agreement in [AGENTS.md](AGENTS.md). Projects add
their purpose, constraints and current work. Keep useful decisions and a short
queue in their existing homes; update stale notes and promote recurring lessons.

You choose priorities, set limits and accept results. The agent finds continuing
work, checks current state, maintains its work home and prepares closeout. Start
with one task. Use the [coaching prompt](docs/workflow.md#learn-by-checking) to
understand a choice and verify it yourself.

### Why use the command line?

A **CLI** (command-line interface) runs in a terminal and accepts chat prompts.
It lets you shape your editor and terminal layout, work in project folders and
combine assistants with local tools, MCPs and, where supported, scripts.
See [Codex's examples](https://learn.chatgpt.com/docs/codex/cli).

Project rules and knowledge stay in readable files reusable across compatible
assistants. Verify each assistant loads them; conversations stay with their tools.

## Examples

| Project                                          | What you can do                                                                |
| ------------------------------------------------ | ------------------------------------------------------------------------------ |
| [Files](examples/files/README.md)                | Organize music or pictures through an inventory, proposal and verified trial   |
| [Magic: The Gathering](examples/magic/README.md) | Research and review a Moxfield deck using existing deck and card-catalog tools |
| [Automation](examples/automation/README.md)      | Research existing ways to coordinate devices across app ecosystems             |

Pick an example and start with its prompt.

[Workflow reference](docs/workflow.md) covers session requests, coordination and
adding your projects.
For a combined view in VS Code, open [workspace.code-workspace](workspace.code-workspace).

> **Privacy & analytics:** AI tools may collect usage data; cloud models receive
> prompts and selected context. See [privacy controls](docs/tools.md#privacy-before-first-chat)
> for training opt-outs and Codex's `config.toml` settings to disable optional
> analytics and diagnostic exports. Cloud processing still sends data off-device.

v0 baseline · [Next revision draft](now.md) · [MIT license](LICENSE)

# bons-ai

An open-source template to keep agents in scope as projects grow.
[Read the manifesto](MANIFESTO.md).

- [Share root rules](AGENTS.md). [Set limits per project](docs/workspace.md#how-rules-travel).
- [Give each thread one goal](docs/workflow.md#context-for-one-outcome).
- Long chats drift. [Save decisions and next steps](docs/workflow.md#living-documentation). [Trim stale notes](docs/workflow.md#trim).

## Make it yours

**Offline** · [Browser setup for macOS, Windows or Linux](QUICK-SETUP.md#browser-quick-start) ·
[Windows app](QUICK-SETUP.md#windows-quick-start)

**With an agent**

1. [Fork](https://github.com/neekode/bons-ai/fork) and [clone](QUICK-SETUP.md#get-your-copy), or [download a ZIP](QUICK-SETUP.md#get-your-copy) for private work.
2. [Review privacy](docs/tools.md#privacy-before-first-chat). [Start a CLI agent](QUICK-SETUP.md#start-a-cli-agent) at the root. Ask it to read `AGENTS.md`.
3. In chat, use your project name in this [command](docs/workflow.md#session-requests).

```text
init new root [your project name]
```

The agent offers to [turn off optional analytics](docs/workspace.md#privacy-first),
then asks about your goal, first task and limits. Cloud requests still reach your provider.

Try [`init new root Garden Club`](QUICK-SETUP.md#start-a-new-project).
Use `context` to pick up where you left off, `advance` to take one step
and `check` to review it.

## Where to go next

- [Take your project to another platform](docs/standard.md) or [check the map format](workspace.schema.json).
- [Check what you need](docs/tools.md#what-you-need), [choose a CLI](docs/tools.md#cli-setup) or [use an API key](docs/tools.md#use-an-api-key).
- [See what setup creates](docs/workspace.md#initialize) or [use an existing project](QUICK-SETUP.md#already-have-a-project).
- [Try a two-visit exercise](examples/files/README.md#try-it-over-two-visits) with fictional files and no account.
- [Find the right thread](docs/workflow.md#task-continuity-and-closeout) when you come back.
- [Grow from one project](docs/workspace.md#grow-from-one-node) to [independent repositories](docs/workspace.md#independent-repositories).
- [Make the workflow your own](docs/workflow.md#make-the-workflow-your-own) or [use it in a private project](docs/workflow.md#using-bons-ai-in-a-private-project).

## Contributing

Found a confusing step, tried another CLI or fixed a broken example?
Open an issue or send a small pull request. Include what you tried, what
you expected and what happened. [Use fictional data](docs/workflow.md#share-a-reproducible-example)
and leave private workspaces, credentials and chat logs out.

Contributions under the [MIT license](LICENSE) can also be used in private
and commercial products. Share only material you have the right to contribute.
Credit sources and keep required notices.

To cite this work, credit the **bons-ai contributors** and include the
[source](https://github.com/neekode/bons-ai) and revision you used.
[How the format evolves](docs/standard.md#maintain-the-standard).

[How to check a change](now.md#check-the-template) · [Examples](examples/README.md) ·
[Building an interface](docs/tools.md#building-an-interface)

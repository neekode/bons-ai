# Set up bons-ai

For a new project, use the [browser](#browser-quick-start) or
[Windows](#windows-quick-start) version. You can also [get a copy](#get-your-copy)
and [start an agent](#start-a-cli-agent) in any terminal. To [try it by hand](examples/files/README.md#try-it-over-two-visits),
all you need is a text editor.

## Browser Quick Start

For macOS and other desktops, try the single-file **`bons-ai.html`**
prototype. Open a trusted copy directly in a modern browser. It runs
offline with JavaScript. If you have a source checkout, [build the
standalone page](now.md#build-browser-quick-start) first.

1. Enter a project name. Optionally describe it in up to 100 words and
   add one checkable task and any limits. Leave secrets out.
2. Choose **Download ZIP**. Save it privately. On a Mac, [double-click the
   ZIP in Finder](https://support.apple.com/guide/mac-help/zip-and-unzip-files-and-folders-on-mac-mchlp2528/mac)
   if your browser hasn’t expanded it already. Choose a fresh location.
   Avoid merging folders. The ZIP and extracted copy both contain your answers.
3. Open the folder containing `workspace.json`. Try `projects/garden-club/README.md`
   for **Garden Club**. On return, open that same folder. Running the page
   again makes another starter.

For assistance, [review privacy](docs/tools.md#privacy-before-first-chat),
[start your client](#start-a-cli-agent) in that folder, and paste the
optional first message in its chat. The page has no access to your terminal
or credentials. There is no second initialization step.

The page uses a [browser download](https://developer.mozilla.org/en-US/docs/Web/API/HTMLAnchorElement/download).
If it’s blocked, try **Download again** or use the [file-based setup](#get-your-copy).
The current test covers Edge on Windows. The Safari and Finder trial is
[still open](now.md#next).

## Windows Quick Start

Open a trusted copy of `bons-ai.exe` on Windows with .NET Framework 4.8.
This is a local, unsigned prototype. If you have the source, see
[build it yourself](now.md#build-windows-quick-start). You can move the
EXE on its own. There's no installer, account or package manager to set up.

1. Enter a **project name**. Choose the existing **Create in** folder.
   Check the preview. `Garden Club` makes a new `garden-club` folder inside it.
   Choose a local folder outside shared drives, sync services and public repos
   for private work.
2. Add a description of up to 100 words. **Add a first task and limits**
   lets you describe a result, how to check it and what to leave alone.
   These optional answers become plain text in the project. Leave secrets out.
3. Choose **Create workspace**, then **Project notes**. The folder holds
   the starter and [three project files](docs/workspace.md#set-up-the-project).
   A matching project can reopen unchanged. A different project at that
   path needs a different name or location.

You can stop here. To work with an agent, use **CLI guide** to
[review privacy](docs/tools.md#privacy-before-first-chat), then choose
**Copy prompt**. **Open terminal** starts PowerShell in the new
folder. [Launch your client](#start-a-cli-agent) and paste the prompt in
its **chat**. You already have a project, so skip `init new root`.
**Use Codex** offers a separate [optional sign-in](docs/tools.md#codex-in-quick-start).
For an existing checkout, [adopt it in place](#already-have-a-project).

**Coming back?** Choose **Open existing…** and select `workspace.json` in
the current folder, even if you moved it. Quick Start reads the map and
checks the route to the notes without rewriting them. It recognizes the
[one-project layout](docs/workspace.md#example-map). For a custom layout
or several projects, use [`init reopen`](#already-have-a-project).

## Get your copy

**For a fork**, choose [Fork on GitHub](https://github.com/neekode/bons-ai/fork).
In **your fork**, choose **Code → HTTPS** and copy its URL.
In a terminal, replace `FORK-URL` with that URL. Start where you want
the new `bons-ai` folder to live.

```sh
git clone FORK-URL bons-ai
cd bons-ai
```

**For private work**, open [the repository](https://github.com/neekode/bons-ai),
choose **Code → Download ZIP** and extract it outside any public checkout
or shared folder. This gives you a local copy without a Git remote or
history. See [keeping your project private](docs/workflow.md#using-bons-ai-in-a-private-project).

[Forks of public repositories are public](https://docs.github.com/en/pull-requests/reference/forks).
Git can pick up your new `workspace.json` and `projects/` files. Keep private
work separate from contributions and review files before sharing them.
Leave existing projects in place and [add them later](#already-have-a-project).

## Start a CLI agent

A **CLI** is a command-line interface. You type a command in a terminal to
start the agent. Once you see the agent's chat prompt, you can talk to it
in plain language.

1. Open a terminal in the top folder of your copy. Look for `AGENTS.md`,
   `docs/` and `examples/` together. If you're in a subfolder, go back to
   the top before starting the agent.
2. Choose **one** installed agent below. If you need one, follow the
   [installation guide](docs/tools.md#cli-setup). Review
   [privacy and access](docs/tools.md#privacy-before-first-chat) and use
   your normal sign-in or [an API key](docs/tools.md#use-an-api-key).
3. Run the matching launch command. Wait for the agent's prompt.

| Terminal | Check the folder | Codex | Claude Code | Gemini CLI |
| --- | --- | --- | --- | --- |
| Windows PowerShell | `Get-Location` then `Get-ChildItem -Name` | `codex` or `codex.cmd` | `claude` | `gemini.cmd` |
| macOS or Linux shell | `pwd` then `ls` | `codex` | `claude` | `gemini` |

If your agent doesn't automatically load [AGENTS.md](AGENTS.md), tell it
“Read the AGENTS.md in this folder before my next request.” Check that it
can read the file. [More about instruction loading](docs/tools.md#shared-instructions).

## Start a new project

Type this [session command](docs/workflow.md#session-requests) **in the agent
chat**. Replace `Garden Club` with a project name or a private alias.
Spaces are fine. Leave out the square brackets and any leading slash.

```text
init new root Garden Club
```

The first question is whether you want to turn off all optional analytics
and diagnostic uploads for this client. Say **yes**, **show me first** or
**leave it alone**. [See what each choice does](docs/workspace.md#privacy-first).
If you're using a cloud model, it has already received your first message.

Next, tell the agent what you're making, the first useful result and any
limits. You can answer in one message.

> Garden Club is for our volunteers. Our first project is a seed library.
> If we lend one of three packets, we should see two left. Start fresh,
> use made-up data and keep member details out of the files.

The agent creates a workspace map, project instructions and a short project
README. It checks the files and shows you what to do next.
[See exactly what setup writes](docs/workspace.md#initialize). Use `init`
on its own to preview setup without changing anything.

## Try one task and come back

1. Ask `context Seed library`. Look for the goal, limits and first check.
   Repeating the same setup request should leave your work intact.
2. To try a change, ask `advance Seed library. Record one fictional loan
   in the project README only. Check the remaining count and leave the
   return as the next step.` Expect two packets left.
3. On your next visit, [resume the thread](docs/workflow.md#task-continuity-and-closeout)
   if available. Have the agent read `AGENTS.md` and ask `context Seed library`.
   Even without the chat, it should find two packets left and the pending return.
4. Ask `check Seed library. If we return the packet, how many are available?
   Leave files unchanged.` Expect three in the proposed result and two still
   recorded in the README.

## Already have a project?

- **Bring in an existing project.** Ask `init adopt my Catalog repository.
  Use its current README as the work home. Leave its files and Git history
  unchanged.` Identify the checkout when asked.
- **Return to this workspace.** Ask `init reopen`. The agent checks the
  current folders and reports any missing sources. On another machine,
  [reconnect your sources](docs/workspace.md#move-or-reopen-a-workspace).
- **Continue a task.** Find the [matching thread](docs/workflow.md#task-continuity-and-closeout)
  and ask for `context`. If the thread is unavailable, start from the project
  README. Ask for `advance` when you're ready to do a specific step.

## Verify workspace access

If you want to try a read-only example before setup, send this in chat.

> Read AGENTS.md and workspace.example.json. Give me context for the Files
> project. Name its instructions, work home and first check. Use only the
> fictional example. Leave files and saved tasks unchanged.

Look for [Files instructions](examples/files/AGENTS.md) and the
[Files README](examples/files/README.md) in the response. The agent should
explain how to check the album reference. You can also follow the
[two-visit exercise](examples/files/README.md#try-it-over-two-visits) by hand.

## Install Node.js and npm for npm-based tools

Skip this for Quick Start or an installed client. Node.js runs JavaScript programs and npm
installs packages. Check `node --version` and `npm --version` in the terminal.
Use `npm.cmd --version` in Windows PowerShell. If needed, install
[Node.js LTS](https://nodejs.org/en/download), reopen the terminal and
check that both commands print version numbers. Return to
[CLI setup](docs/tools.md#cli-setup).

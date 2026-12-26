# Tools and integrations

## What you need

| Goal | Tools |
| --- | --- |
| Read the rules, update notes or try an example | A folder and a text editor |
| Prepare a new workspace offline on a Mac or another desktop | [`bons-ai.html`](../QUICK-SETUP.md#browser-quick-start), a browser with JavaScript and ZIP extraction |
| Create a project offline with [Windows Quick Start](../QUICK-SETUP.md#windows-quick-start) | `bons-ai.exe` and [.NET Framework 4.8](https://learn.microsoft.com/en-us/dotnet/framework/install/on-windows-11) |
| Ask an agent to set up or continue work | One client with file access and its chosen model or account |
| Install a client through npm | Node.js and npm for that installation and its launcher |
| Track changes or clone repositories | Git |
| Check just the [map](workspace.md#check-a-map) or build the browser page | Node.js 24.4+, with no package install |
| Check real folders and Git boundaries or run the full map tests | Node.js 24.4+ and Git |

Session commands are requests you type in a conversation. They work
through the [shared instructions](#shared-instructions). You can start
without installing a hook, editor extension, background service or MCP server.

## Start with one CLI

Choose a client that can read an approved folder, follow instructions, show
its work and request permission for changes. A [CLI agent](../QUICK-SETUP.md#start-a-cli-agent)
runs in any terminal. An app with the same capabilities
can use the same prompts. With a chat-only client, share a reviewed extract
and apply changes yourself.

Read [privacy before first chat](#privacy-before-first-chat). Launch the
client in the selected directory and try the [access check](../QUICK-SETUP.md#verify-workspace-access).
Verify the working directory, actual reads and available tools when switching
clients. Check each client's own saved tasks.

## Privacy before first chat

Quick Start and the local map checker send no analytics. The client you
choose has its own defaults. To minimize collection from the start, review
[optional analytics](#turn-off-optional-analytics) **before launching it**.
The agent's first setup question can only affect future activity.

A cloud model receives your request and any context the client includes.
Use a made-up project name for a trial. Review access to files, connected
tools, history, [training and sharing](#training-and-sharing) and provider
retention separately. For device-only processing, use local models and
tools and verify what leaves the device before using sensitive material.

See [OpenAI API data controls](https://developers.openai.com/api/docs/guides/your-data),
[Claude data usage](https://code.claude.com/docs/en/data-usage) or
[Gemini terms and privacy](https://geminicli.com/docs/resources/tos-privacy/).

## CLI setup

Start with a tool you can access. Review account requirements and cost.
These commands are for Windows PowerShell. For another platform use the
provider's guide. Before using npm, follow the
[Node.js and npm checks](../QUICK-SETUP.md#install-nodejs-and-npm-for-npm-based-tools).

| CLI | Install if needed | Check and launch | Provider guidance |
| --- | --- | --- | --- |
| Codex | `npm.cmd install -g @openai/codex` | `codex.cmd --version` then `codex.cmd` | [Setup](https://learn.chatgpt.com/docs/codex/cli) and [access](https://learn.chatgpt.com/docs/auth) |
| Claude Code | `winget install Anthropic.ClaudeCode` | `claude --version` then `claude` | [Setup](https://code.claude.com/docs/en/setup) and [first session](https://code.claude.com/docs/en/quickstart) |
| Gemini CLI | `npm.cmd install -g @google/gemini-cli` | `gemini.cmd --version` then `gemini.cmd` | [Setup](https://geminicli.com/docs/get-started/installation/) and [access](https://geminicli.com/docs/get-started/authentication/) |

Claude and Codex also document standalone installation. For a native Codex
install, use `codex` in place of `codex.cmd` throughout this guide. If a command is
missing after installation, reopen the terminal and check the installation.
For an npm launcher blocked in PowerShell, try its `.cmd` form. Follow the
provider's troubleshooting steps and keep machine protections enabled.

## Codex in Quick Start

**Use Codex** looks for an installed `codex.exe` and shows its path. Check
the location. Quick Start uses Windows' cached signature checks and requires
the OpenAI publisher before launching it. If it can't verify the file,
choose a trusted copy or [use a terminal](../QUICK-SETUP.md#start-a-cli-agent).
Local setup and other clients work independently.

- **Open Codex** starts a session in the workspace. It does not send the
  suggested prompt. Check the folder, permissions and loaded tools first.
- **Sign in with ChatGPT** asks the CLI to start its browser sign-in.
  **Use an OpenAI API key** passes a masked entry to `codex login --with-api-key`
  over standard input after confirmation. API usage is billed separately.
  Either sign-in may replace the existing login for this user. Codex can
  store credentials in a local file or system credential store. See
  [Codex authentication](https://learn.chatgpt.com/docs/auth). Use `codex logout`
  in the same profile to sign out. Keep an existing login if it works.
- **Disable optional analytics for this launch** starts checked. Quick Start
  requests the [listed Codex settings](#optional-codex-analytics-and-diagnostic-exports)
  for each command it launches. Clearing the box leaves the client's settings
  alone. This doesn't edit the profile or affect sessions opened elsewhere.
  Managed settings, model requests and data retention still apply.

## Use an API key

Keep an existing sign-in if it meets your needs. A key authenticates provider
requests. The client supplies local tools and the
[initialization procedure](workspace.md#initialize) defines the work.
A model endpoint alone cannot inspect a folder.

### OpenAI with Codex

Check `codex.cmd login status` privately before changing an existing login.
For API billing, review [pricing](https://developers.openai.com/api/docs/pricing) and choose
the intended [Platform project and key](https://platform.openai.com/api-keys).
Usage is billed through the API account. Some cloud features require ChatGPT
sign-in. See [Codex authentication](https://learn.chatgpt.com/docs/auth).

Have your credential manager supply `OPENAI_API_KEY` to a trusted PowerShell
session. Run this block yourself before launching the assistant. The pipe
passes the key through standard input. Never paste its value into a prompt,
command, workspace file or log.

```powershell
if ([string]::IsNullOrWhiteSpace($env:OPENAI_API_KEY)) {
    throw "Provide OPENAI_API_KEY through your private credential manager first."
} else {
    $env:OPENAI_API_KEY | codex.cmd login --with-api-key
    if ($LASTEXITCODE -ne 0) { throw "Codex login failed." }
    codex.cmd login status
}
```

Codex can cache credentials in an OS store or local file. Keep both outside
Git. After a stored login, open a fresh terminal without the injected variable.
Confirm the intended login there and start `codex.cmd` in the workspace.
Test a real request separately using the [fictional example](../QUICK-SETUP.md#verify-workspace-access).
Then use the same `init` request as any other client.

### Another provider

[Gemini CLI](https://geminicli.com/docs/get-started/authentication/) supports
a Gemini API key through `GEMINI_API_KEY`. Use its private setup, check file
access and verify its [session controls](https://geminicli.com/docs/cli/session-management/).
Keep model choice, endpoint, budget and secrets with the client. Changing
providers requires no project rewrite or transcript transfer.

## Continue and close a Codex task

Use [native controls](https://learn.chatgpt.com/docs/developer-commands)
after matching the [project and outcome](workflow.md#task-continuity-and-closeout).
Replace `<id>` with the verified session ID. Use IDs when names repeat.

| Where | Action |
| --- | --- |
| PowerShell in the project | `codex.cmd resume` opens the picker. `codex.cmd agents` opens the command center. `codex.cmd resume <id>` selects a known session. |
| After a move | `codex.cmd resume --all` searches across directories. Check the working directory. An explicit `-C <directory>` takes precedence. `--last` alone selects the latest session in the current directory. |
| Inside the conversation | `/rename` names the outcome, `/compact` shortens long context and `/ps` shows background terminals. `/quit` exits while preserving the saved session. |
| After the final handoff | Confirming `/archive` stops a running turn and removes the task from active lists while keeping history. Restore with `codex.cmd unarchive <id>` in PowerShell, then resume. |

Reconcile useful child results before closing. Check the whole task family
after archive and restore. A partial list can omit children. Preserve shared
services and report any pending confirmation. The client's
[subagent limits](https://learn.chatgpt.com/docs/agent-configuration/subagents#global-settings)
govern spawned agents. The project's primary task allowance is a separate
working agreement.

### Optional editor shortcuts and task lookup

The workflow needs no IDE or editor configuration. If you use VS Code,
[workspace.code-workspace](../workspace.code-workspace) opens the bundled
examples together. The [project map](workspace.md#reading-the-map) works
independently of that view.

If you want shortcuts, use one launcher per primary directory to open the
agent's resume picker. Reuse it when Nodes share a folder. After a move, check the
working directory, loaded rules, effective tools and selected Git root.
Do not launch duplicate clients to find a thread.

This template includes no automatic selector or enforced task cap. A front
end can use native IDs and [thread listing](https://learn.chatgpt.com/docs/app-server#list-threads-with-pagination--filters)
where supported. Check all relevant pages and filters before treating an
empty result as complete. Keep client bindings and private IDs local.

## Turn off optional analytics

Use this checklist when the person says yes to the [privacy question](workspace.md#privacy-first).
A preview uses the same checklist without edits.

1. Identify the selected client, version, login type and effective settings.
   Check the current documentation. Inspect just the relevant settings,
   without printing secrets or copying configuration into the project.
2. Cover usage metrics, crash reports, feedback uploads, tracing and
   diagnostic exports. Check the front end and enabled integrations too.
   Explain the effect on features and who else would be affected. Use the
   narrowest supported settings. Get agreement before changing anything
   that affects other apps, projects, profiles or accounts.
3. Apply only agreed changes. Keep the original values private for undo.
   Respect managed controls and keep required security, billing, service
   and audit functions intact. If a control is unavailable, say so.
4. Recheck effective settings in a fresh client when safe. Report what is
   off, still enabled, required, pending restart or unknown and how to
   restore the previous values. A settings check alone cannot prove zero
   outbound traffic.

| Client | Controls to review |
| --- | --- |
| Codex | [Built-in analytics](https://learn.chatgpt.com/docs/config-file/config-advanced#observability-and-telemetry), feedback submission and separate log, trace and metric exporters. See the example below. |
| Claude Code | [Telemetry settings](https://code.claude.com/docs/en/data-usage#telemetry-services) include `DISABLE_TELEMETRY=1` and `DISABLE_ERROR_REPORTING=1`. Check feedback and survey controls and any [configured exporters](https://code.claude.com/docs/en/monitoring-usage) separately. Some features can become unavailable. |
| Gemini CLI | Set [`privacy.usageStatisticsEnabled`](https://geminicli.com/docs/reference/configuration/) to `false`. Check [telemetry](https://geminicli.com/docs/cli/telemetry/) separately, including `telemetry.enabled` and environment overrides. |
| Other client | Follow that client's documented controls. Report gaps rather than guessing keys or editing unrelated tools. |

### Training and sharing

Training preferences are a separate choice. Review them with the account
owner before changing them.

- With a personal ChatGPT sign-in, turn off **Settings → Data controls →
  Improve the model for everyone** to opt out for new conversations.
  Review any environment-sharing controls shown by your client. Submitting
  feedback can share the associated conversation. Check
  [ChatGPT data controls](https://help.openai.com/en/articles/7730893-data-controls-in-chatgpt).
- With an OpenAI API key, review the organization and project's
  [sharing settings](https://platform.openai.com/settings/organization/data-controls/sharing).
  Keep feedback, evaluation, fine-tuning and input/output sharing disabled
  for private work. API data is excluded from training by default unless you
  opt in. Other applications and SDKs can have their own tracing controls.

### Optional Codex analytics and diagnostic exports

<details>
<summary>Configure these settings only if you choose Codex</summary>

The default user-level file is `%USERPROFILE%\.codex\config.toml` on Windows
or `~/.codex/config.toml` elsewhere. Changes can affect all Codex workspaces
for that user. Project-level files cannot set the `otel` section. Check
[managed requirements](https://learn.chatgpt.com/docs/enterprise/managed-configuration)
and the effective profile before proposing edits.

1. Check `codex.cmd --version` and the current
   [configuration reference](https://learn.chatgpt.com/docs/config-file/config-reference).
   Open the existing file and keep it open through verification.
2. Find each setting below. Update existing keys and add missing sections
   only once. TOML keys belong to the preceding section until the next
   header. Dotted and inline forms count too. Check the
   [TOML table rules](https://toml.io/en/v1.0.0#table) if unsure.
3. Review only the intended changes. Preserve unrelated settings and keep
   the editor's undo history available. Share only redacted error details.
4. Check syntax with a TOML-aware editor or parser. Restart the selected
   client when work can safely pause and check for configuration errors.
   Undo the edits if startup fails. A version check alone cannot validate
   a configuration.

```toml
[analytics]
enabled = false

[feedback]
enabled = false

[otel]
exporter = "none"
trace_exporter = "none"
metrics_exporter = "none"
log_user_prompt = false
log_agent_responses = false
log_guardian_assessments = false
log_sse_deltas = false
```

When effective, these settings disable built-in analytics, `/feedback`
submission and the listed diagnostic exports. Fewer diagnostics can make
troubleshooting harder. Check any host app separately. Model requests,
provider retention, local history and training controls are independent.

</details>

## Shared instructions

AGENTS.md is the only instruction format supplied. Start with an explicit
request to read the applicable files. Codex normally loads project guidance
from the Git root down to the working directory. An independent checkout
can start a new chain. A ZIP may have no Git root to discover. Verify
actual reads from the parent and the project. Follow links explicitly.

Keep essential project protections usable in an independent checkout.
Report missing shared guidance. An independent team can adopt a reviewed
agreement locally, keeping the source revision and local differences.
Review future updates deliberately. A link to another repository grants no
authority to execute its tools.

> Check this client's instruction loading. If an extra file is needed,
> create only a minimal project-local pointer to AGENTS.md. Keep the rules
> in AGENTS.md and show me how to verify the loaded instructions.

Check the chosen client's guidance for [Codex](https://learn.chatgpt.com/docs/agent-configuration/agents-md),
[Claude](https://code.claude.com/docs/en/memory) or
[Gemini](https://geminicli.com/docs/cli/gemini-md/).

## Building an interface

Keep the project map, instructions and handoff readable on their own.
Let the interface handle sign-in, model selection, permissions, analytics
and native thread lookup. Test a return visit without that interface.
The template bundles no AI runtime and requires no account of its own.

Both Quick Start versions use [the same map](standard.md#map-v1) and
produce the same handoff. The [browser page](../QUICK-SETUP.md#browser-quick-start)
generates a ZIP. The Windows app writes a new folder and can open a
terminal. Only the optional [Codex controls](#codex-in-quick-start) know
about a particular provider. Keep that separation when adding a client.

Before distributing a client, check what you ship and how it connects.

- **Using an installed client.** For Codex, the [app-server protocol](https://learn.chatgpt.com/docs/app-server)
  supports custom interfaces. Identify your client, preserve approvals
  and explain which files and requests reach the provider. Check the
  host app's analytics independently of the runtime's settings. In
  [Codex 0.180.0](https://github.com/openai/codex/blob/rust-v0.180.0/codex-rs/cli/src/main.rs#L4082-L4101),
  app-server defaults analytics off. Check `codex app-server --help`, the
  actual launch flags, effective user settings and exporters for your build.
- **Bundling code.** Review the exact release and dependencies. For the
  open-source Codex components, follow the [Apache 2.0 license](https://github.com/openai/codex/blob/main/LICENSE)
  and [NOTICE](https://github.com/openai/codex/blob/main/NOTICE). Include
  the license, preserve applicable notices and mark modified files. The
  template's MIT license covers its own material.
- **Calling a hosted API.** Review the provider's terms, billing, data
  handling and end-user disclosures. Never ship a shared key. See the
  [OpenAI Services Agreement](https://openai.com/policies/services-agreement/).
- **Offering Sign in with ChatGPT directly.** Check the [specific terms](https://openai.com/policies/sign-in-with-chatgpt-terms/)
  for your scopes. Persistent tokens stay local under user control. ChatGPT
  plan use requires a user-controlled runtime, a free path to that feature
  and express consent for background use. Review eligibility for
  [paid or hosted apps](https://developers.openai.com/siwc/token-sharing-open-source/).

Document actual data flows, retention and ways to opt out or disconnect.
Check the release against applicable law, agreements and platform rules.
Test each privacy promise against the distributed build.

## MCPs and external integrations

Check application features, catalogs, packages, plugins, CLIs, APIs and
MCPs before building. Compare actual operations, compatibility, maintenance,
permissions and cost. Reuse findings while the inputs and capabilities hold.

The Model Context Protocol (MCP) lets assistants use tools and context
from a server. That can be a local process or a remote service. See the
[MCP architecture](https://modelcontextprotocol.io/docs/learn/architecture)
and [local connection guide](https://modelcontextprotocol.io/docs/develop/connect-local-servers).

1. Define the job and inspect available operations.
2. Review permissions and data destinations. Get direction before installation
   or account connection. Share only nonsecret configuration.
3. Prove one permitted, representative operation and inspect the result.
4. Check startup and shutdown, including whether each client starts another
   local process. Keep connections with a real consumer.

[Magic](../examples/magic/README.md) explores catalog and deck tools.
[Automation](../examples/automation/README.md) explores cross-vendor software.
Neither example ships a connection.

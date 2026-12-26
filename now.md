# bons-ai work queue

This is the place to improve the template. Keep your own tasks in your
project's README or queue. Our goal for the [v1 workflow](docs/workflow.md)
is simple. You can return in a different client or checkout and recover
what to do next from the files alone.

## Check the template

For a docs change, follow the edited links and try the instructions in a
fresh copy with fictional data. Use the [manifesto](MANIFESTO.md) as a test.
Can a person with just the files pick up the work and name one thing
they should leave alone? For a map or checker change, run these
commands from the root with Node.js 24.4 or later and Git. They use local
files and temporary folders. No package install or account is needed.

```sh
node tools/check.mjs workspace.example.json
node --test tools/check.test.mjs
```

The practice map should report `3/3 Node routes`. The tests cover the
documented setup files, a handoff after a move, independent checkouts and
invalid routes. They do not run an AI client. If you change the examples,
also check the [optional editor view](workspace.code-workspace).

For a pull request, describe the change, how you checked it and any limits.
Include your client and version when relevant. Run `git status --short`
and inspect both `git diff` and `git diff --cached`. Review untracked files
separately. For a branch, inspect the full comparison and individual commits
against the intended base. Leave personal maps, projects, local paths and
private logs out of the contribution.

## Build browser Quick Start

Run these commands in a trusted **source checkout** containing `quick-start/`
with Node.js 24.4+. No package install or server is needed.

```sh
node --test quick-start/portable.test.mjs
node quick-start/build-portable.mjs
```

Open `quick-start/dist/bons-ai.html` on its own. The source file
`quick-start/portable.html` is the layout used by the build. The generator
includes the original vector artwork and creates small, uncompressed ZIP
archives following the [ZIP format](https://pkware.cachefly.net/webdocs/casestudies/APPNOTE.TXT).

Both builds use the file list and English handoff text in `quick-start/starter.json`.
Both test suites use `quick-start/cases.json`. Each row starts a separate
project. Check the suggested ID, original Unicode name and description.
These IDs describe the launchers' defaults. Readers always use the stored ID.
Review every included file before sharing either build. Generated projects
omit the launcher source, binaries and the template's own citation metadata.
Rebuild both after changing a guide, example or map.

## Build Windows Quick Start

Run this in a trusted **source checkout** containing `quick-start/`.
Use Windows PowerShell 5.1 and the .NET Framework 4.8 compiler and WPF
libraries. The build runs offline and needs no package restore.

```powershell
powershell.exe -NoProfile -STA -File .\quick-start\Build.ps1 -Test
```

Open `quick-start\dist\bons-ai.exe`. Add `-Preview` to render sample
screens in the same ignored folder. Tests use temporary directories and
synthetic input. They do not sign in or make a model request.

## Next

- [ ] **Mac handoff.** Open the standalone HTML offline in Safari. Try the
      form at high zoom and with VoiceOver. Save a ZIP with a non-English
      name, extract in Finder and move it. Check the map, project rules
      and task by hand, then use **Open existing** on Windows. Record
      the OS and browser versions and any download or filename changes.
- [ ] **Language trials.** Follow the [language plan](docs/standard.md#languages-and-platforms).
      Test translations with fluent reviewers. Compare the same two map
      examples and failure cases with a reader in another language.
- [ ] **Windows first run.** Try the single EXE on a clean Windows profile
      without a CLI. Check keyboard navigation, scaling and moving the
      project. Separately test an approved Codex login and sign-out in an
      isolated profile. Review signing before public distribution.
- [ ] **First visit.** Have a new user follow the [README](README.md)
      from a fork or ZIP. Note the first step needing help. Check privacy,
      terminal versus chat input, and the loaded instructions.
- [ ] **Privacy choice.** On an isolated client profile, try accepting,
      previewing and skipping the [analytics changes](docs/workspace.md#privacy-first).
      Check effective settings after restart, managed or unavailable controls
      and the undo path. A preview, repeat or refusal should cause no changes.
      Never include real credentials or usage logs in a report.
- [ ] **Setup and return.** Try [Garden Club](QUICK-SETUP.md#start-a-new-project)
      with a live client. Check the preview, skipped questions, three new
      files, repeat setup and [return visit](QUICK-SETUP.md#try-one-task-and-come-back).
      Try `init adopt` and `init reopen` after a move with one missing
      checkout. Verify IDs and Git history. A [key-based trial](docs/tools.md#use-an-api-key)
      needs a provider and budget chosen by the person running it.
- [ ] **Thread continuity.** Try the [Files exercise](examples/files/README.md#try-it-over-two-visits).
      Test a matching thread, ambiguous results, a new outcome, read-only
      lookup and returning from the README alone. Check archive and restore
      only with a selected practice thread.
- [ ] **Collaboration.** Try two distinct assignments with the same CLI,
      then with different clients. Check boundaries and what each can recover.
- [ ] **Examples.** Try [Magic](examples/magic/README.md) with an export.
      Separately, vet a read-only connector before any approved trial.
      Verify a selected public deck and catalog lookup. Record the source,
      revision, operations, retrieval time and a checked result in the example.
      Test a selected [automation](examples/automation/README.md) on the
      actual devices only with permission.
- [ ] **Release review.** After learner checks, compare the proposed changes
      with v0. Choose a release label separately from the workflow version.
      Confirm project stewardship, contribution provenance, the public
      name and retained notices. Check the source revision and artifact
      contents. Tagging and publication need separate direction.

Keep short observations beside the relevant item. Move durable results into
the guide or example they improve and retire completed steps.

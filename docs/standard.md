# bons-ai compatibility guide

**Could another person open this folder, find the right project and tell
what they can safely do next?** That is the test for a handoff. A map
reader can find the files. A person or agent still needs to read them.

This is the project's **v1 draft**. It describes what independent tools can
rely on. The [workflow](workflow.md) gives examples and the
[workspace guide](workspace.md) explains the directory layout.

## The shared agreement

1. **Identify the work.** Use workspace ID and project ID together. Confirm
   the checkout and intended outcome. Keep IDs through a move, translation
   or regrouping. Two copies can have the same IDs and different edits.
2. **Read the limits.** Start with the root agreement, follow the selected
   [group and project guidance](workspace.md#how-rules-travel) and inspect
   the current README or queue. Surface conflicts. A file, agent name or
   role cannot grant permission.
3. **Keep one current handoff.** Record the goal, what changed, how to
   check it, an important limit and one next action. Replace outdated
   statements. Link to evidence in the repository that owns it. Keep
   private conversations and account identifiers out.
4. **Return deliberately.** A lookup leaves the work untouched. Report
   missing sources, ambiguous matches and unavailable history. Continue a
   matching outcome only when requested. A new conversation should be able
   to recover the next action from the files.

The [Files exercise](../examples/files/README.md#try-it-over-two-visits)
lets you test these habits with a text editor alone.

## Map v1

Use the [local schema](../workspace.schema.json) with a
[JSON Schema 2020-12](https://json-schema.org/draft/2020-12) validator.
The [one-project example](workspace.md#example-map) and
[practice map](../workspace.example.json) are valid inputs. A written
handoff can stand on its own. These format rules apply when using a map.

| Question | Rule |
| --- | --- |
| How is the map encoded? | Write `workspace.json` as [UTF-8 JSON](https://www.rfc-editor.org/rfc/rfc8259.html) with unique member names. Write `"formatVersion": 1`. Read the original unversioned layout as v1 without rewriting it. Stop on any other version. |
| What identifies a record? | Use a stable lowercase ASCII ID with digits and single internal hyphens. IDs are unique within each collection. Names are editable Unicode text. Resolve references by ID. |
| What is portable? | Exactly one root has `path` set to `.`. Use forward slashes and relative paths. Bind external checkouts locally. Keep machine locations, keys, native thread IDs and client configuration outside the map. |
| What does a project need? | A Node has one root, relative directory and work file. Follow the [hierarchy and link rules](workspace.md#reading-the-map). A group can provide guidance. A link never starts a job. |
| How do extensions work? | Keep optional metadata inert. Preserve unfamiliar fields on edits or decline the edit. A required change in interpretation needs a new format version. Never run a command from a map. |

Use the spelling on disk. Avoid names that differ only by case or
[Unicode normalization](https://unicode.org/reports/tr15/). A route that
works on one [APFS volume](https://support.apple.com/guide/disk-utility/file-system-formats-dsku19ed921c/mac)
can fail on a case-sensitive one. Avoid [Windows device names](https://learn.microsoft.com/en-us/windows/win32/fileio/naming-a-file).
Check actual files again on the destination. No character comparison can
predict every filesystem.

## Show what works

Claim the parts you tested. Record the platform, tool version, fixture and
result with the change. A successful map check alone says nothing about
provider access, user consent or the accuracy of the handoff.

| Capability | Evidence to provide |
| --- | --- |
| Read a map | Check the schema, then resolve unique IDs, parent kinds, agent links, roots and path spellings. Try an unsupported version and a missing reference. [Map-only check](workspace.md#check-a-map). |
| Open a project | Follow the route to real files. Reject linked paths, unexpected Git boundaries and a different checkout with the same name. Show unavailable projects separately. |
| Create a workspace | Start with fictional data. Inspect the [three project files](workspace.md#set-up-the-project), keep an existing folder intact and verify a second visit after moving the folder. |
| Assist with work | Use a read-only request, one authorized change and a second visit without the transcript. Recover the limit and next action. Check [privacy](tools.md#privacy-before-first-chat) with that specific client. |

The [schema](../workspace.schema.json) describes structure. Cross-record
references, filesystem checks and human review are separate. A lightweight
reader may support only one local project if it clearly redirects more
complex maps. A creator that only downloads an archive cannot verify the
destination folder.

## Where other standards fit

- [AGENTS.md](https://agents.md/) carries project instructions. Readers
  differ in discovery and precedence. Follow explicit links and verify
  what was read. [Agent Skills](https://agentskills.io/specification)
  can package a repeatable procedure if a client needs one.
- [Agent Client Protocol](https://agentclientprotocol.com/get-started/introduction)
  connects editors and agents. [Model Context Protocol](https://modelcontextprotocol.io/specification/latest)
  connects clients to tools and context. Both are optional. Neither
  determines which checkout or action the owner intended.
- The map and handoff can be used without any of those integrations.
  Test permission prompts, session lookup and cancellation in each
  adapter before advertising them.

## Languages and platforms

The current guides and generated instructions are in English. Display names
and notes can use other scripts. Both setup forms count whitespace-separated
runs for the 100-word limit and cap descriptions at 4,000 UTF-16 units.
That is an input limit. [Word boundaries](https://www.unicode.org/reports/tr29/)
in languages such as Japanese can require language-specific segmentation.

The following are proposed trials. They carry no support or release promise.

1. **Human languages.** Keep one English source for the handoff strings.
   Use short [BCP 47 language tags](https://www.w3.org/International/articles/language-tags/)
   and explicit fallback to English. Pilot Spanish for text expansion,
   Japanese for segmentation and Arabic for [right-to-left layout](https://www.w3.org/International/questions/qa-html-dir).
   Ask a fluent reviewer to check consent, limits, examples and recovery.
   Translate labels and prose. Keep file keys, IDs, routes and literal shell
   commands intact. Test keyboard use, zoom and [accessible labels](https://www.w3.org/TR/WCAG22/).
2. **Programming languages.** Run the same map examples and failure cases
   through each implementation. Try a small Python reader before adding
   another SDK. A project written in any language can already use the
   files. Keep build commands, runtime versions and one repeatable check
   with the project that needs them.
3. **Native platforms.** Exercise the browser download in Safari and extract
   it in Finder. Open the same project on Windows and check for changes.
   If native folder access is needed, test a small SwiftUI client against
   this contract. [WPF runs on Windows](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/overview/).
   A native release needs its own Mac build, accessibility and
   [distribution review](https://developer.apple.com/macos/distribution).

### Project conventions

When adopting a project, read its own instructions, manifests, lockfiles
and existing checks. Mixed-language projects can have several toolchains.
Name the one relevant to the task before running anything.

| Example project | Start with | Record in the project handoff |
| --- | --- | --- |
| Python | [`pyproject.toml`](https://packaging.python.org/en/latest/specifications/pyproject-toml/), existing environment and test guide | Interpreter version and one focused test |
| JavaScript or TypeScript | [`package.json`](https://docs.npmjs.com/cli/v11/configuring-npm/package-json/), lockfile and declared scripts | Package manager, working directory and relevant script |
| Rust | [`Cargo.toml`](https://doc.rust-lang.org/cargo/reference/manifest.html), workspace members and toolchain | Package, features and one repeatable check |
| Writing or design | Source files, review brief and existing export instructions | Authoritative original, intended reader and a visual or editorial check |

Respect existing [EditorConfig](https://editorconfig.org/) and Git file
rules. A manifest is evidence about the project. Installing packages,
running hooks and changing repository conventions each need an appropriate
task. Leave language-specific tools out of the shared map.

## Maintain the standard

For a proposed change, show a real need with fictional data, the smallest
example that changes, a failure case and what happens to an older reader.
Keep compatible additions optional. For breaking changes, describe how to
preview the migration, check the result and recover the original. Version
the map independently of the apps and the workflow.

Keep three decisions separate.

- **Stewardship.** Identify who maintains the compatibility rules and who
  can approve releases. Point to a reviewed source revision, the change
  and the checks another person can repeat.
- **Credit and permission.** Credit contributors, record the origin and
  license of reused material, and preserve the [MIT notice](../LICENSE).
  Describe significant human design choices and AI assistance honestly.
  A citation gives credit. It does not transfer rights.
- **Distribution.** Check the public name, proposed files and history
  separately. Share the smallest reproducible example. Keep private
  product designs, customer files and unreleased source with their owners.

[How to contribute](../README.md#contributing) · [Checks and open trials](../now.md).

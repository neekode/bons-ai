# Automation · coordinate devices across apps

Find an existing way to run one routine across vendors. This project covers
research and planning. A device trial is a separate decision.

## Start here

> Read this project's AGENTS.md and README. Ask about the exact device
> models, the routine and what needs to work offline. Compare existing
> options using current official evidence. Identify cloud dependencies
> and propose a small trial. Leave accounts, software and devices unchanged.

## Next

- [ ] Choose one routine and identify the models involved. Check whether
      an existing app or integration supports the exact operations. Propose
      one trial and explain what it would establish.

## Capture the need

| Device or routine | Current app and model | Desired behavior | Evidence |
| --- | --- | --- | --- |
| Lighting | Owner to supply | Control a selected group together | Unknown |
| Daily routine | Owner to describe | Coordinate two devices | Unknown |

Start with what already works. A shared dashboard, an automation engine and
a device protocol solve different problems. Explain which part is missing
before considering custom code.

[Home Assistant](https://www.home-assistant.io/) is one candidate.
Compare its [integrations](https://www.home-assistant.io/integrations/)
with exact device models. Check [local control](https://www.home-assistant.io/faq/is-my-data-private/)
for the chosen operation. Some devices rely on vendor services. If the
trial would need a new host or account, include the
[setup requirements](https://www.home-assistant.io/installation/) in the proposal.

## Return to the decision

| [Request](../../docs/workflow.md#session-requests) | What to check |
| --- | --- |
| `context Automation` | Which routine is selected and what constraints matter? |
| `discover Automation` | Which existing app or integration best supports it? |
| `check Automation` | Which operations are documented for this model and what is unverified? |
| `advance Automation` | Complete the selected research step and propose the smallest useful trial. |
| `docs Automation` | In your copy, update the evidence, source and next decision in place. |
| `trim Automation` | Identify overlapping notes and superseded options for review. |

For example, a handoff might say “The guide covers group control for this
model. Offline behavior remains unknown. Next, the owner decides whether
to test one group.” Recheck the evidence when a model or firmware changes.
Keep household details and live access settings in their private homes.

**Learner checkpoint.** Explain which component controls the routine,
which protocol the device uses and whether a cloud service is involved.
Show the evidence for one model and name what a real trial still must prove.

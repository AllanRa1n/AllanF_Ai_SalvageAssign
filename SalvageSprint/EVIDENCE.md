# Week 1 evidence

Keep this short. Bullet points, a small table and one diagram or code trace are enough. This is your checkpoint record, not an extra report. Replace the prompts as you work.

Name: Allan Fedioutchek
Exact Unity version: 6000.3.26f1
Checkpoint commit / repository: All stages done, last committed updated stage 2 and now committing stage 3 and stage 4 as done as well.
Current stage and anything unfinished: All stages done but no implemented counterexamples or experiments yet.

## Initial prediction

Three observations the rival needs, including one it might not have:

Seeing a pickup across a gap proves / does not prove reachability because: Could depend on the size of the gap, but if gap size is big enough then since target is remembered then the AI should theorectically go for
said target next. If it wasn't visible by the AI and therefore was not remembered, then target is not reachable.

One question about NPC behaviour:
You can have NPC's with set behaviors, but how does it work when you have NPC's that have their own memory and change their behavior based on the players actions (for example, likes/loves, dislikes/hates the player etc.)?

## One complete trace

Use one actual situation. Include the observation data, derived facts, selected task and reason, movement request/result, and how feedback affects a later decision. Identify the responsible code locations. A tiny state diagram can accompany this trace.

## Scenario record

| Scenario | Predicted result | Observed result and short evidence / remaining issue |
|---|---|---|
| Normal loop and restart | Collects, deposits cargo, continues searching for more cargo, finish and can restart | All things worked as intended from the predicted results |
| Carrying cargo | Status will be true for delivering the cargo and AI won't search for more cargo until current one is delivered | Works as inteded from the predicted results |
| Hidden / remembered pickup | If cargo is not visible it should be ignored, if there's a remembered target then AI should go to pick up said remembered cargo | Works as inteded from the predicted results |
| Target taken | If target is taken AI should look for next available target if they are visible or remembered | Works as intended from the predicted results |
| Unreachable target | Identifies the closes target as unreachable and looks for a new target instead that is reachable | Works as intended after implementations |
| No usable pickup | Should explore and look for pickups even if none are visible or remembered | Works as intended from the predicted results |

Supplied test result, with any added tests identified:
Live walkthrough checked by / recording link if used:

## One correction and one independent check

The original weakness and why it happened:
What I changed and why it addresses the cause:
My counterexample or experiment: prediction, observed result, and one limitation:

## Collaboration and help

People I discussed or playtested with: Emil Rotmark, Max Borg & Midas Meng
Code, sources or substantive tools/AI assistance I used, and how I verified them:
If unfinished: what works, exact reproduction steps, and the help I need: I don't necessarily need help, just need to setup my own counterexample and an experiment.

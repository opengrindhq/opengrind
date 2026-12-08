## Pattern

Two runners that move at different speeds, then a restart from the head. When memory is free, a set of visited nodes does the same job.

## Key insight

Once a walk enters a loop it never leaves. When the runners meet inside the loop, the distance from the head to the loop start equals the distance from the meeting point on to the loop start. So a fresh pointer from the head meets the slow one exactly at the loop start.

## Questions that lead there

1. Walk the list and keep a record of the nodes. When do you stop, and what does a repeat tell you?
2. How much memory does that record take for ten thousand nodes?
3. Can a walk that never ends avoid repeating a node?
4. If two walkers move at different speeds around a loop, what happens to the gap between them?
5. Where they meet, how far is it from the head to the loop start, compared with the meeting point to the loop start?
6. So which pointer should you restart, and at what speed?

## Traps

- **Returning the meeting point.** Ask: "Is the node where they met the first node of the loop?" Let them run `meeting-point-trap`.
- **Comparing values.** Ask whether two different nodes can share a value. Let them run `repeated-values-no-loop`.
- **Trusting the fast pointer's next link.** Ask what happens when the fast pointer is on the last node. Let them run `single-node`.

## Prerequisites

- Linked lists and following next links.
- Reasoning about what a walk does once it enters a loop.

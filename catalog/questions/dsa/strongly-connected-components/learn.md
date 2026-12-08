## Pattern

One depth-first walk, with a stack of vertices waiting to be placed in a group, and a low value that says how far back each vertex can get.

## Key insight

Two vertices share a group only when each can reach the other. A vertex that cannot get back to anything earlier than itself is the first one reached in its group, so the group is everything above it on the stack.

## Questions that lead there

1. If two vertices can reach each other, what does the walk from one look like when it comes back?
2. In a single chain of one-way edges, can any two vertices reach each other? What does that tell you about counting connected pieces?
3. Walk the graph and note entry numbers. What is the earliest entry a vertex can still reach, while its group is open?
4. When a vertex can reach nothing earlier than itself, which vertices belong to its group?
5. What should happen when the walk meets a vertex whose group is already finished?

## Traps

- **Ignoring directions.** Ask whether a one-way chain is one group. Let them run `one-way-chain`.
- **Counting walks that stop.** Ask whether a diamond of one-way edges forms any loop. Let them run `diamond`.
- **Reusing finished groups.** Ask what a vertex can learn from a group that has already closed. Let them run `feeder-cycle`.

## Prerequisites

- Depth-first search on a directed graph, with entry order.
- Stacks, and popping a whole group off one.

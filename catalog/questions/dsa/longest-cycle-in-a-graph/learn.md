## Pattern

Each node has one way out, so every walk is forced. Walk through the graph, and a loop shows itself when a walk comes back to a node it already passed.

## Key insight

Two walks that meet share everything after the meeting point. So a node only needs one walk through it. Label each walk, and remember the step at which each node was reached. A walk that reaches a node with its own label has found a loop, whose length is the current step minus that node's step.

## Questions that lead there

1. From one start, what happens to the walk when it runs for longer than the number of nodes?
2. When a walk revisits a node, how many steps separate the two visits?
3. Which nodes lie on the loop, and which only lead into it?
4. If a walk meets a node from an earlier walk, what does that tell you?
5. How many times is each node visited across all starts?

## Traps

- **Starting from one node only.** Ask whether every loop passes through node 0. Let them run `start-zero-trap`.
- **Counting the tail.** Ask whether the first node of the walk always belongs to the loop. Let them run `tail-trap`.
- **Reading a meeting with an earlier walk as a loop.** Ask whether reaching a node that an earlier walk visited closes a loop for this walk. Let them run `joins-earlier-walk`.
- **Forgetting the answer can be -1.** Ask what a walk that ends with -1 means. Let them run `all-dead-ends`.

## Prerequisites

- Arrays used as adjacency lists.
- Following pointers, and spotting a repeat in a sequence.

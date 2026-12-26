## Pattern

Keep the nodes that are still waiting on a stack, and let each new node answer the ones it is larger than.

## Key insight

A node still waiting has met no larger value yet. So the waiting values never rise from oldest to newest, and the newest is the smallest. A new value checks the newest first, and stops at the first one that isn't smaller.

## Questions that lead there

1. Show `question`. What is the answer for the node that holds 5? How did you find it?
2. What is the simplest way to do that for every node? Show `scan-each-node`, then step through it.
3. Look at column 4 of the grid. How many nodes find node 4, each on its own?
4. If the values never rise, how many looks is that for 10,000 nodes?
5. Turn it round. When the 6 arrives, which earlier nodes can it answer?
6. Nodes 0 and 1 are both waiting. Could node 1 hold a larger value than node 0? Why not?
7. So which waiting node should a new value check first, and when can it stop? Show `waiting-nodes`, then step through it.
8. Node 3 holds 2, the same as node 2. What should happen?
9. How many times can one node go on the stack, and come off? Show `skipped-pairs`, and ask why each cross is safe.
10. Which nodes are on the stack at the end, and what are their answers?

## Traps

- **Counting an equal value as larger.** Ask: "Does an equal value end the wait?" Let them run `equal-not-greater`.
- **Answering only one waiting node.** A single check in place of the inner loop leaves the others at 0. Let them run `pops-many`.
- **Taking the largest later value.** The answer is the first larger one, not the largest. Let them run `zig-zag`.
- **Writing down the position.** The stack holds positions, but the answer is a value. Let them run `two-increasing`.

## Prerequisites

- Walking a linked list from its head to its last node.
- Using a stack: push, pop and look at the top.

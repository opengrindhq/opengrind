## Pattern

A walk over a binary tree where each node reports one number up to its parent.

## Key insight

Every edge carries a fixed number of moves. That number is the coins below the edge minus the nodes below it, in size. A node can work out what its branch sends up from its own coin and what its two children report.

## Questions that lead there

1. Pick one edge. Which coins have to cross it, and how many?
2. For one branch, how do its coins compare with its nodes? What does a surplus mean, and what does a shortage mean?
3. If each child tells you its surplus or shortage, can a node work out its own?
4. Does a short branch still have to pass its surplus up?
5. Which child edges do you count moves for?

## Traps

- **Counting one child only.** Ask: "Can both children be short at once? What does each one need?" Let them run `left-empty5`.
- **Counting only the coins going up.** Ask: "Where do the coins for an empty branch come from?" Let them run `left-empty5`.

## Prerequisites

- Recursion over a binary tree.
- Thinking about the flow across an edge.

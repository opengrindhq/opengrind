## Pattern

Answer a question about every subtree in one bottom-up pass, carrying each subtree's totals up to its parent.

## Key insight

A subtree's total and size are its own value plus those of its two children. So one walk that returns those two numbers for each subtree is enough to check every node's average.

## Questions that lead there

1. To know a node's average, what two numbers about its subtree do you need?
2. How could you get those two numbers for a node from the numbers of its children?
3. Which order do you need to visit the nodes in, so that the children are done before the parent?
4. How do you turn a total and a size into the average the statement asks for?
5. What does a leaf's average equal, and does it count?

## Traps

- **Rounding to nearest.** Ask what 5.5 rounds down to. Let them run `round-trap`.
- **Skipping leaves.** A leaf always equals its own average. Let them run `single-node`.
- **Forgetting the node itself.** Its own value belongs in its subtree's sum. Let them run `two-nodes`.

## Prerequisites

- Recursion over a binary tree, and the order of post-order visits.
- Integer division, and rounding down.

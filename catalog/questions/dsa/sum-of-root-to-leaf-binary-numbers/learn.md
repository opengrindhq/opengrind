## Pattern

A walk down a tree that carries a value along each path, and adds up what it finds at the leaves.

## Key insight

Reading a path from the root is building a binary number one bit at a time. Each new bit doubles what came before and adds itself. The walk can do that work on the way down, so no path ever has to be stored.

## Questions that lead there

1. What number does the path 1, 0 spell? What about 1, 0, 1?
2. When you move from a node to its child, how does the number change?
3. Which nodes contribute to the total? Only the leaves, or every node?
4. What if you read the bits from the leaf back up to the root? Would the numbers still match the statement?
5. What should happen to the other branch once you have found one leaf?

## Traps

- **Reading the bits backwards.** Ask: "Which bit is the most significant, the root's or the leaf's?" Let them run `balanced-mix`.
- **Stopping at the first leaf.** Ask: "How many leaves does this tree have, and what happens to the rest?" Let them run `all-ones-fork`.
- **Counting a one-child node as a leaf.** Ask: "Should a node with one child count as a leaf?" Let them run `skew-right`.

## Prerequisites

- Binary trees and recursive walks.
- Binary numbers: what a bit at each position is worth.

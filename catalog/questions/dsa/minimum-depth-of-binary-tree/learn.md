## Pattern

Walk the tree outward from the root, one level at a time, and stop at the first leaf.

## Key insight

The shortest way down is the first leaf you reach when you look at nodes in order of their distance from the root. A node with one child is not a leaf, so a missing side can never end a path.

## Questions that lead there

1. What makes a node a leaf? Does one child count?
2. If you walk down one side, can you stop at its first leaf? Why or why not?
3. Which leaf do you want, the first you reach or the deepest?
4. If you visit every node level by level, what does the first leaf you see tell you?
5. Could you stop before visiting the whole tree?

## Traps

- **Counting a missing child as depth 0.** Ask what a node with one child really has below it. Let them run `one-child-trap`.
- **Taking the deepest leaf.** Ask whether the question wants the longest path. Let them run `uneven-branches`.
- **Walking a long chain with recursion.** Ask how deep the call stack goes on a chain of 100,000 nodes. Let them run `long-chain`.

## Prerequisites

- Binary trees: nodes, children, leaves.
- Levels and what it means for a node to be closer to the root.

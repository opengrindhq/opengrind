## Pattern

Walk a tree from the top down, passing a running value to each child and checking it at the end of each path.

## Key insight

Each node only needs the amount left over from its parent. A path is an answer only when it ends at a leaf and that leftover is exactly zero.

## Questions that lead there

1. What makes a node a leaf? Which nodes can end a path?
2. If the path so far adds up to some number, how much is still missing from the target?
3. What do you pass down to a child, and what do you check at a leaf?
4. What happens if you check the total at a node that still has children?
5. How would you carry those leftovers through a tree that is 5000 nodes deep?

## Traps

- **Stopping above a leaf.** Ask whether a node in the middle of the tree is an answer. Let them run `any-node-trap`.
- **Calling a one-child node a leaf.** Ask what a node with only a left child looks like at its end. Let them run `single-child-trap`.
- **Trusting a total at the root.** Ask whether the root alone is a path. Let them run `extreme-trap`.
- **Forgetting the empty tree.** Ask what an empty tree has in place of a path. Let them run `empty-tree`.

## Prerequisites

- Binary trees: nodes, children, leaves.
- Walking a tree with a stack or a queue.
- Integer arithmetic with negative numbers.

## Pattern

Use the order of a search tree to decide a whole side at once. One check at a node can throw away everything on one side.

## Key insight

Everything on the left of a node is smaller than it and everything on the right is larger. So if a node is below the range, its whole left side is too, and the answer can only come from the right. Once you know which side to keep, the problem is the same on that side, on a smaller tree.

## Questions that lead there

1. If the root is outside the range, do you have to look at both of its sides?
2. Suppose the root is below `low`. What can you say about every node on its left?
3. A node is removed. What happens to the in-range nodes that were under it?
4. Can a node deep in the tree be outside the range even when the root is fine?
5. When a node stays, what is left to do with its two sides?

## Traps

- **Dropping a subtree.** A removed node can still have in-range nodes under it. Let them run `rebuild-trap`.
- **Checking only the root.** Nodes further down can be out of range too. Let them run `deep-cut`.
- **Forgetting that nothing may be left.** When every node is out of range, the answer is an empty tree. Let them run `nothing-left`.
- **Swapping the sides.** A root below the range sends you to the right side, not the left. Let them run `root-too-small`.

## Prerequisites

- Binary search trees: left is smaller, right is larger.
- Recursion over a tree, and rebuilding a result from its subtrees.

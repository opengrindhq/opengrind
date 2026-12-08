## Pattern

Divide a tree by deciding one node at a time, and let each decision say which side of the cut the rest of its subtree needs.

## Key insight

The search order of a binary search tree tells you where the cut passes. If a node is small, its left subtree is entirely small and stays whole, so only its right subtree can cross the cut. The result is built on the way back up, by hanging each part on the node that owns it.

## Questions that lead there

1. If the root is at most the target, which of its subtrees can hold values on both sides?
2. If the root is above the target, which subtree is the one to look at?
3. When you split a child subtree, what do you get back, and where should it go?
4. How many nodes does one path from the root to a leaf touch, and how many nodes does the walk have to visit?
5. If you split a node's child into two parts, which part should hang on the node, and which should go up?

## Traps

- **Moving a whole subtree at once.** Let them run `straddle-trap`: a subtree can have values on both sides of the target.
- **Rebuilding the parts from values.** Let them run `balanced-split`: the output keeps the original shape, not just the values.
- **Putting a value equal to the target on the wrong side.** Let them run `single-equal`: the target itself belongs to the first tree.

## Prerequisites

- Binary search trees: smaller values on the left, larger on the right.
- Recursion, and returning more than one value from a call.
- Changing child links in place.

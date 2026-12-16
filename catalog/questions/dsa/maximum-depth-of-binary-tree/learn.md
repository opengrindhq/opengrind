## Pattern

A tree's depth is decided by its longest branch, so the question is how to visit every level or every branch without losing the deep ones.

## Key insight

The depth is the number of levels that contain at least one node. Walking the tree one level at a time counts exactly those levels, and it never follows a branch past the point where it ends.

## Questions that lead there

1. Put up `question`. Pick a tree where the root has only a right child. What does following only the left side report?
2. Put up `question`. In the tree `1, 2, 3, 4, 5, 6, 7`, how many nodes are there, and how many levels?
3. If you find a leaf, can you be sure it is the deepest one?
4. Put up `walk` and step it. What makes a pass start, and what does a pass with no nodes left tell you?
5. Step `walk` again. Where do the nodes in the second row come from?

## Traps

- **Following one side only.** Ask where the deepest node could be. Let them run `right-chain`.
- **Counting nodes.** Ask whether a full tree of seven nodes has seven levels. Let them run `balanced-seven`.
- **Stopping at the first leaf.** Ask whether a leaf on the left must be the deepest. Let them run `left-short-right-deep`.
- **Empty trees.** Ask what the answer is for no nodes. Let them run `empty-tree`.

## Prerequisites

- Binary trees: a node, its left and right children, and a leaf.
- Queues or lists used as a walk through a structure.

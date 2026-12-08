## Pattern

Rebuild a tree from a level-order list by filling empty child positions in order.

## Key insight

In a level-order list, a value that doesn't fit the next empty position means that position is empty, so it can be dropped. Each value must also stay inside the limits set by all of its ancestors, not only its parent.

## Questions that lead there

1. If the tree were a complete tree laid out like a heap, which index would each child have?
2. Does a missing child leave a gap in the list? How would you know which child is missing?
3. Pick a node. What values may appear anywhere below its left child?
4. Take a value far down the tree. Which ancestors limit it?
5. When a value doesn't fit the next empty position, what does that tell you about that position?
6. As you place each value, what should you keep track of?

## Traps

- **Heap layout.** Ask whether a missing child changes the shape of the tree. Let them run `heap-trap`.
- **Parent only.** Ask what limits a node deep in a subtree besides its parent. Let them run `parent-only-trap`.
- **Ragged shapes.** Ask what happens to the list when a node has only one child. Let them run `ragged`.
- **Single node.** Check that a one-value list returns that value. Let them run `single-zero`.

## Prerequisites

- Binary search tree rules: smaller values on the left, larger on the right.
- Level order and inorder traversal of a tree.
- Using a queue to visit nodes in order.

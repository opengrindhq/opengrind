## Pattern

A walk that visits a tree in sorted order, rewiring each node as the walk reaches it.

## Key insight

In a search tree, the walk that goes left, then the node, then right, reaches the values from smallest to largest. Each node can be attached to the right of the one before it, once its left subtree has been finished.

## Questions that lead there

1. If you read every value from smallest to largest, which node is first?
2. Which nodes are finished before a given node is reached?
3. What does the new chain need each node's left pointer to be?
4. What does each node's right pointer need to point at?
5. When a node is reached, which of its pointers can you still safely change, and which must you read first?

## Traps

- **Chaining the root first.** Ask what the chain should start with when the root has a smaller left child. Let them run `trap-root-left`.
- **Missing the left subtree.** Ask where the nodes smaller than the root are when the root is reached. Let them run `trap-left-subtree`.

## Prerequisites

- Binary trees, and what a left and right child are.
- Walking a tree with recursion or with an explicit stack.
- Changing a node's pointers without losing the part of the tree still to visit.

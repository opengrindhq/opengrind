## Pattern

Rebuild a tree from a preorder list by reading the nodes in order, where each flag says whether a node is a leaf.

## Key insight

In a full tree, the leaf flag tells you everything about that node. An internal node is always followed by its complete left subtree, and then by its complete right subtree. Reading in order with one position builds both, without looking at the values at all.

## Questions that lead there

1. What does the very first node in the list have to be?
2. If a node is a leaf, what comes next in the list?
3. If a node is internal, where does its left subtree end?
4. Once the left subtree is done, which position holds the right child?
5. How many positions does the whole subtree of one node take?
6. Can you settle each node the moment you reach its position?

## Traps

- **Restarting the right side at the position after the root.** Ask: once the left subtree is finished, which position is the next unread one? Let them run `shared-index-trap`.
- **Splitting the remaining nodes evenly.** Ask whether the left and right subtrees always have the same size. Let them run `uneven-split-trap`.

## Prerequisites

- Preorder traversal of a binary tree.
- Writing a function that builds and returns a subtree.

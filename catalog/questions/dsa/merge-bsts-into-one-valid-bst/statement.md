You are given `n` small binary search trees in the list `trees`, indexed from 0. Each tree has at most three nodes: a root with up to two children, and those children have no children of their own. Every tree is a valid binary search tree, and no two roots share a value. Two leaves in different trees can hold the same value.

A leaf is a node with no children. A tree with a single node has that node as its leaf.

In one move, pick two different trees `i` and `j` such that some leaf of tree `i` holds the same value as the root of tree `j`. Replace that leaf with tree `j`, so the leaf's place is taken by tree `j`'s root and its children. Then remove tree `j` from the list.

<figure data-figure="question"></figure>

Make `n - 1` moves so that one tree is left. Return the root of that tree if it is a valid binary search tree. In a valid tree, every node in a left subtree is smaller than its node, and every node in a right subtree is larger. If no sequence of moves leaves a valid binary search tree, return null.

A tree is written in level order: the root first, then each level from left to right, with `null` for a missing child. Write the answer the same way, with no `null` after the last real node. If there is no valid tree, the answer is the empty tree, written `[]`.

## Constraints

- `1 <= n == trees.length <= 5 * 10^4`
- Every node value is between `1` and `5 * 10^4`.
- Each tree has between 1 and 3 nodes, and each input tree is a valid binary search tree.
- No two roots in `trees` have the same value.

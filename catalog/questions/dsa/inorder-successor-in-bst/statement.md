In a binary search tree, every value in a node's left subtree is smaller than the node's value, and every value in its right subtree is larger. You are given the root of such a tree, `root`, and one of its nodes, `p`. No two nodes hold the same value.

Return the node with the smallest value that is bigger than `p`'s value. If no value in the tree is bigger, return null.

<figure data-figure="question"></figure>

## Constraints

- The tree has between 1 and 10,000 nodes.
- Every node value is an integer between -100,000 and 100,000.
- `p` is a node of this tree.

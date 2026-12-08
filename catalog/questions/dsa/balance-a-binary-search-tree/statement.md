The input is a binary search tree, given by its top node. Build a new search tree that holds exactly the same values and is evenly shaped, then return its top node.

A tree is balanced when, at every node, the heights of the left and right subtrees differ by at most 1. An empty subtree has height 0.

If more than one balanced tree is possible, return any one of them.

Trees are written in level order, with `null` for a missing child and trailing `null`s left off.

## Constraints

- The tree has between 1 and 10^4 nodes.
- Every value is an integer from 1 to 10^5.
- Every value in the tree is different.
- The input is a valid binary search tree.

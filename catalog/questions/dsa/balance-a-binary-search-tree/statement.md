You are given the root of a binary search tree: at every node, smaller values are on the left and larger values are on the right.

Return the root of a balanced binary search tree that holds exactly the same values.

A tree is balanced when, at every node, the heights of the left and right subtrees differ by at most 1. The height of a subtree is its number of levels, so an empty subtree has height 0.

The tree below is not balanced. The left side of its root is three levels high, and the right side is empty.

<figure data-figure="question"></figure>

If more than one balanced tree is possible, return any of them. You may change the given tree or build a new one.

Trees are written level by level from the top, with `null` for a missing child and trailing `null`s left off.

## Constraints

- The tree has between 1 and 10^4 nodes.
- Every value is an integer from 1 to 10^5.
- Every value in the tree is different.
- The input is a valid binary search tree.

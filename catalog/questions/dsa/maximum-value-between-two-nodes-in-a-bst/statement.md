A binary search tree holds distinct integers. For every node, all values in its left subtree are smaller than the node's value, and all values in its right subtree are larger.

You are given the root of such a tree and two different values, X and Y. Both are in the tree. X may be the larger one.

A node lies between X and Y when its value is in the range from one to the other. Both ends count, so X and Y themselves are in the range.

Return the largest value among the nodes that lie between X and Y.

<figure data-figure="question"></figure>

## Constraints

- The tree has at least 2 and at most 10^5 nodes. It can be one long chain.
- Every value is an integer from 1 to 10^9, and all values are distinct.
- X and Y are different, and both are values of nodes in the tree.

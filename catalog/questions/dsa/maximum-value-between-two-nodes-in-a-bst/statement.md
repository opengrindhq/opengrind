A binary search tree holds distinct values. Every node's left subtree holds smaller values and its right subtree holds bigger ones, and both subtrees are binary search trees too.

You are given the root of such a tree, and two values X and Y. X and Y are different, and both appear in the tree.

A node lies between X and Y when its value is at least the smaller of X and Y and at most the bigger of them. Return the biggest value among the nodes that lie between X and Y, counting X and Y themselves.

## Constraints

- The tree has at least 2 and at most 10^5 nodes.
- Every value is an integer from 1 to 10^9, and all values are distinct.
- X and Y are different, and both are values of nodes in the tree.

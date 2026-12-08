A binary tree stores one integer in each node. Every node has at most a left child and a right child.

Call a node good when no node on the path from the root down to it, including the node itself, holds a bigger value than the node. The root is always good, since nothing sits above it.

Given the root of the tree, return how many of its nodes are good.

## Constraints

- The number of nodes is between 1 and 10^5.
- Each node's value is between -10^4 and 10^4.

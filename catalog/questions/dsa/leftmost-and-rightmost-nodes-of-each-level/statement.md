You are given a binary tree. Each node holds an integer, and it may have a left child and a right child. The root is the top node. Two nodes are on the same level when they are the same number of steps below the root.

Return the values of the leftmost and rightmost node of every level, in one list, from the top level down. For each level, list the leftmost value first, then the rightmost value. When a level has only one node, list its value once.

<figure data-figure="question"></figure>

Left and right are decided by where a node sits in the tree, not by its value. Values may repeat: when the leftmost and rightmost nodes of a level are different nodes with the same value, list both. If the tree is empty, return an empty list.

## Constraints

- `0 <= number of nodes <= 10^5`
- `-10^4 <= value of each node <= 10^4`

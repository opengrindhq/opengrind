A binary tree is given. Each node holds an integer, and each node may have a left child and a right child. The root is the top node. Two nodes are on the same level when they are the same distance from the root.

Return the leftmost and rightmost node values of every level, starting from the top level and going down. For each level, list the leftmost value first, then the rightmost value. When a level has only one node, its value is listed once.

Left and right are decided by where a child hangs in the tree, not by its value. If the tree is empty, return an empty list.

## Constraints

- `0 <= number of nodes <= 10^5`
- `-10^4 <= value of each node <= 10^4`

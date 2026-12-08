You are given the root of a binary tree of integers. Give each node a diagonal number. The root is on diagonal 0. A right child is on the same diagonal as its parent. A left child is on the diagonal one number higher than its parent.

Return the values of all the nodes as one list. List the diagonals in order of their numbers, starting from 0 and going up. Inside one diagonal, list the nodes from top to bottom, meaning the shallower node first. When two nodes on one diagonal are at the same depth (the same number of steps from the root), the one further left comes first.

The tree is given as a list in level order: the root first, then the children of each node from left to right, with `null` for a missing child. Trailing `null` values are left out.

## Constraints

- `1 <= number of nodes <= 10^5`
- `-10^4 <= value <= 10^4`

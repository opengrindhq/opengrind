You are given a binary tree with at least one node. Each node holds a whole number that is zero or more. A leaf is a node with no children.

A path starts at one leaf and ends at a different leaf, moving along the edges of the tree. The path may pass through the root or not. Its sum is the total of every node value on it, including both leaves.

Return the largest sum of any such path. If the tree has only one leaf, return `-1`.

## Constraints

- `1 <= number of nodes <= 500`
- `0 <= value of each node <= 10^4`

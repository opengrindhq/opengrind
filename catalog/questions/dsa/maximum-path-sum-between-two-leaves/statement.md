You are given the root of a binary tree with at least one node. Each node holds an integer that is zero or more, and values may repeat. A leaf is a node with no children.

A path starts at one leaf and ends at a different leaf, moving along the links between parents and children, and visits no node twice. It may pass through the root or not. Its sum is the total of every node value on it, including both leaves.

Return the largest sum of any such path. If the tree has only one leaf, return `-1`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= number of nodes <= 500`
- `0 <= value of each node <= 10^4`

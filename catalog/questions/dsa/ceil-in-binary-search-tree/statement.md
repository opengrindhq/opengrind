A binary search tree is a binary tree where, for every node, each value in its left subtree is smaller than the node's value, and each value in its right subtree is larger. No value appears twice in the tree.

Given such a tree and an integer `key`, return the smallest value in the tree that is greater than or equal to `key`. That value is the ceil of `key`. If no value in the tree is at least `key`, return -1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= number of nodes <= 10^5`
- `0 <= value of each node <= 10^9`
- `1 <= key <= 10^9`

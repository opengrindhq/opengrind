Decide whether a binary tree is a valid binary search tree. The tree is given by its `root`.

A tree is valid when, for every node, each value in its left subtree is strictly smaller than the node's value, each value in its right subtree is strictly larger, and both subtrees are valid too. A repeated value breaks the rule.

Return `true` if the tree is valid, and `false` otherwise.

## Constraints

- `1 <= number of nodes <= 10^4`
- `-2^31 <= node value <= 2^31 - 1`

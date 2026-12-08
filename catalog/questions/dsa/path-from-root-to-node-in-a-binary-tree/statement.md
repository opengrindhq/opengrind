You are given a binary tree and a value `x`. Return the values on the path from the root down to the node holding `x`, as a list that starts at the root and ends at `x`.

The tree comes as a list `levels` in level order. The first entry is the root. After it comes one pair of entries for each node, taken in level order: the node's left child, then its right child. A missing child is written as -1. So `levels` has `2 * (number of nodes) + 1` entries.

All node values are distinct, and `x` is the value of some node in the tree.

## Constraints

- `1 <= number of nodes <= 10^5`
- `1 <= value of each node <= 10^5`
- All node values are distinct.
- `x` is the value of a node in the tree.
- `levels` has `2 * (number of nodes) + 1` entries, where -1 marks a missing child.

You are given the root of a binary tree and two node values, `source` and `destination`. Node values are distinct, and both values appear in the tree.

Every edge joins a node to its left child or to its right child. The path from `source` to `destination` follows edges of the tree. It may climb toward the root and then go back down. Label each edge on the path `L` if it joins a node to its left child, and `R` if it joins a node to its right child, however you walk it.

A turn is a place on the path where two neighbouring edges have different labels. Count the turns on the path.

Return the number of turns. If `source` and `destination` are the same node, the path has no edges, so the answer is 0.

The tree is given in level order, with `null` for a missing child.

## Constraints

- `1 <= number of nodes <= 10^5`
- Node values are distinct integers from `-10^5` to `10^5`.
- `source` and `destination` are both values in the tree.

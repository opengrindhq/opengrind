You are given the root of a binary tree. Each node holds an integer. The tree is given as a level-order list, with `null` for a missing child.

A path is a run of nodes in which each node is joined to the next by an edge. No node may appear twice. A path does not have to go through the root, and it may bend at any node. Its score is the total of the values of the nodes it uses. A path can be a single node.

Return the largest score that any non-empty path can have.

## Constraints

- `1 <= number of nodes <= 3 * 10^4`
- `-1000 <= node value <= 1000`

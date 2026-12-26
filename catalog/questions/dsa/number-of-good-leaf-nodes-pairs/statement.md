You are given the `root` of a binary tree and an integer `distance`.

A leaf is a node with no children. The length of a path is the number of links on it. A pair of two different leaves is good if the shortest path between them has length at most `distance`.

Return the number of good pairs. The order inside a pair doesn't matter, so each pair counts once. If the tree has only one leaf, return 0.

Node values may repeat.

<figure data-figure="question"></figure>

## Constraints

- The tree has between `1` and `2^10` nodes.
- `1 <= Node.val <= 100`
- `1 <= distance <= 10`

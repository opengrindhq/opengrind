You are given the `root` of a binary tree with an integer in each node. Values may repeat.

A node's parent is the node directly above it. Its grandparent is its parent's parent. The root and its children have no grandparent.

<figure data-figure="question"></figure>

Return the sum of the values of all nodes whose grandparent has an even value. If there are none, return 0.

The tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. Trailing `null` entries may be left out. The picture shows `[6, 7, 4, 2, 5, null, 3, 9, null, null, null, 8]`.

## Constraints

- `1 <= number of nodes <= 10^4`
- `1 <= node value <= 100`

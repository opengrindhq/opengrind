You are given the `root` of a binary tree with an integer in each node. The tree has at least one node, and values may repeat.

A node is good when no node on the path from the root down to it holds a bigger value. An equal value above it is fine. The root is always good, since nothing sits above it.

<figure data-figure="question"></figure>

Return how many nodes are good.

The tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. Trailing `null` entries are left out. So `[4, 2, 6, 3, null, 5]` is the tree in the picture, where 6 has a left child 5 and no right child.

## Constraints

- `1 <= number of nodes <= 10^5`
- `-10^4 <= node value <= 10^4`

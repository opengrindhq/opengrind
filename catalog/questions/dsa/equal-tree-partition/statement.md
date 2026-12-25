A binary tree holds an integer in each node. Removing one edge splits the tree into two trees: the part below the edge, and the part that still holds the root.

Given the root of the tree, return `true` if you can remove exactly one edge so that the two trees have the same sum of values. Otherwise return `false`.

A tree with a single node has no edge to remove, so the answer for it is `false`.

The picture shows the tree of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- The tree has at least 1 and at most 10000 nodes.
- `-10^5 <= value <= 10^5` for every node. Values may repeat.

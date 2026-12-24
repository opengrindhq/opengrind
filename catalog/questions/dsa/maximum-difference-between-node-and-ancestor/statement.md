You are given the `root` of a binary tree with an integer in each node. Values may repeat.

Node `a` is an ancestor of node `b` when you can get from `a` to `b` by going only down, one child at a time. A node is not its own ancestor.

<figure data-figure="question"></figure>

Return the largest value of `|a.val - b.val|` over all pairs where `a` is an ancestor of `b`.

The tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. Trailing `null` entries are left out. The picture shows `[8, 3, 10, null, 6, 1, null, null, 14]`.

## Constraints

- The tree holds between `2` and `5000` nodes.
- `0 <= node value <= 10^5`

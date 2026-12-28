You are given `root`, the top node of a binary tree. A binary tree is **full** when every node has either no children or exactly two. A node with only one child breaks the rule, whether that child is on its left or its right.

Return `true` if the tree is full, and `false` otherwise.

<figure data-figure="question"></figure>

The tree always has at least one node, and values can repeat.

It is written as a list, one level at a time from the top, left to right, with `null` for a missing child. A `null` has no entries of its own below it, and trailing `null` entries may be left out. The tree in the picture is `[5, 3, 8, null, 4]`.

## Constraints

- `1 <= number of nodes <= 10^5`
- `1 <= value of each node <= 10^9`

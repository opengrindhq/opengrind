You are given the `root` of a binary tree with an integer in each node. The tree has at least one node, and values may repeat or be negative.

Two nodes are siblings when they have the same parent. The root has no parent, but it is treated as having a sibling. So the root is never part of the answer.

<figure data-figure="question"></figure>

Return the values of all nodes that have no sibling, in any order. If several such nodes hold the same value, return that value once for each of them. If there are none, return an empty list.

The tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. A `null` has no entries of its own below it, and trailing `null` entries are left out. The tree in the picture is `[10, 4, 6, null, 9, 12, null, 2]`.

## Constraints

- `1 <= number of nodes <= 10^5`
- `-10^9 <= node value <= 10^9`

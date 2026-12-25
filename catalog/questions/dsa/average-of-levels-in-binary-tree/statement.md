You are given the root of a binary tree. Each node holds an integer, which can be negative, and values may repeat.

The root is at depth 0, its children are at depth 1, their children at depth 2, and so on. All the nodes at one depth form a level.

Find the average of the values on each level. Return the averages in order, from the root's level down to the deepest one. An average can be a fraction. It is accepted if it is within `10^-5` of the true average.

<figure data-figure="question"></figure>

In the examples the tree is written as a list, from the top level down, each level left to right. `null` marks a missing child. A missing node has no entries of its own, and `null` entries at the end are left out.

## Constraints

- The number of nodes is in the range `[1, 10^4]`.
- `-2^31 <= Node.val <= 2^31 - 1`

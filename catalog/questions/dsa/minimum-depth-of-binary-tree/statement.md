You are given the root of a binary tree. Each node holds an integer and has at most two children, a left one and a right one. Values can repeat.

A leaf is a node with no children. Return the minimum depth of the tree: the fewest nodes on any path from the root down to a leaf. The root and the leaf both count, so a tree with only a root has depth `1`. An empty tree has depth `0`.

<figure data-figure="question"></figure>

The examples write a tree as a list of its values, from the top down and left to right. A missing child is written as `null`, and nothing is written for the children of a missing node. Trailing `null` entries may be left out.

## Constraints

- The number of nodes is in the range `[0, 10^5]`.
- `-1000 <= Node.val <= 1000`

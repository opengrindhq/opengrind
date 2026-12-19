A binary tree holds one integer in each node, and each node has at most a left child and a right child. The tree is given as a list of its values, one level at a time from the top, left to right. A missing child is written as `null`, a missing node has no entries for children of its own, and trailing `null` entries are left out.

Swap the left and right children of every node in the tree. Return the root of the changed tree, which is written the same way.

<figure data-figure="question"></figure>

A node with one child still swaps: that child moves to the other side. An empty tree is written `[]` and stays empty. Values may repeat.

## Constraints

- The tree has between `0` and `100` nodes.
- `-100 <= value <= 100` for every node.

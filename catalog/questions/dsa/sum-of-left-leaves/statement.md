You are given the `root` of a binary tree with an integer in each node. The tree has at least one node, and values may repeat or be negative.

A leaf is a node with no children. A left leaf is a leaf that is the left child of its parent. The root has no parent, so it is never a left leaf.

<figure data-figure="question"></figure>

Return the sum of the values of all the left leaves. If there are none, return 0.

The tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. Trailing `null` entries are left out. So `[5, 3, 7, 4, null, 2, 8]` is the tree in the picture, where 3 has a left child 4 and no right child.

## Constraints

- `1 <= number of nodes <= 1000`
- `-1000 <= node value <= 1000`

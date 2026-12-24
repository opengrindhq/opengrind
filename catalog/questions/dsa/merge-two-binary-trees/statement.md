You are given the roots of two binary trees, `root1` and `root2`. Each node holds an integer.

Lay one tree over the other so the two roots are on the same spot. Two nodes are on the same spot when the same turns from the root, left or right, lead to them. Build the merged tree this way:

- Where both trees have a node on a spot, the merged tree has one node there, holding the sum of the two values.
- Where only one tree has a node, the merged tree has a node there with that value.

Return the root of the merged tree.

<figure data-figure="question"></figure>

Each tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. Trailing `null` entries are left out. An empty tree is `[]`, and merging two empty trees gives an empty tree.

## Constraints

- Each tree has between `0` and `2000` nodes.
- `-10^4 <= Node.val <= 10^4`

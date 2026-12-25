You are given the `root` of a binary tree with an integer in each node, and an integer `x`. Values may repeat.

A triplet is three nodes: a grandparent, its child (the parent), and that parent's child. A triplet's sum is its three values added together.

<figure data-figure="question"></figure>

Return the number of triplets whose sum is strictly greater than `x`. A sum equal to `x` doesn't count. If there is no such triplet, return 0.

The tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. Trailing `null` entries are left out. So `[5, 2, 8, 1, 4, null, 9]` is the tree in the picture, where 8 has no left child.

## Constraints

- The tree has between 1 and 100,000 nodes.
- Each node value is between -10,000 and 10,000.
- -100,000 <= `x` <= 100,000

You are given the root of a binary tree of integers. Replace the value of every node with the sum of all the values in its left subtree and all the values in its right subtree. Use the values the tree held before any change.

A missing child is an empty subtree, and its sum is `0`. So a leaf, which has no children, becomes `0`.

Return the root of the changed tree. Its shape stays the same.

The tree is given as a level-order list, with `null` for a missing child. Values can repeat. The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- The tree has between `1` and `10^4` nodes.
- `-10^4 <= Node.val <= 10^4`

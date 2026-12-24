You are given the roots of two binary trees, `root1` and `root2`.

A flip picks any node and swaps its left child with its right child. Everything under each child moves with it. A node with only one child can be flipped too: the child moves to the other side.

Return `true` if some number of flips, possibly none, can turn the first tree into the second. Return `false` if not. Two trees like that are called flip equivalent.

<figure data-figure="question"></figure>

Each tree is written as a list, one level at a time from the top, left to right, with `null` for a missing child. Trailing `null` entries are left out. An empty tree is `[]`, and it is flip equivalent only to another empty tree.

## Constraints

- Each tree has between `0` and `100` nodes.
- `0 <= Node.val <= 99`
- No value appears twice in the same tree.

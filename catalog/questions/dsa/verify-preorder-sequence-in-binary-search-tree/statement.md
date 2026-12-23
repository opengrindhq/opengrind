In a binary search tree, every number in a node's left side is smaller than the node, and every number in its right side is larger. A side is the child on that side and everything under it. Either side may be empty.

A preorder listing writes a node first, then its whole left side, then its whole right side. Each side is listed in the same way.

<figure data-figure="question"></figure>

You are given a list `preorder` of distinct integers. Return `true` if it is the preorder listing of some binary search tree, and `false` otherwise.

## Constraints

- `1 <= preorder.length <= 10^4`
- `1 <= preorder[i] <= 10^4`
- All the numbers in `preorder` are distinct.

You are given the preorder listing of a binary search tree. The listing writes each node as its value, then the listing of its left subtree, then the listing of its right subtree. A missing child is written as `-1` and takes one place in the list.

<figure data-figure="question"></figure>

Return the values of all leaf nodes, the nodes with no children, in left-to-right order. In a binary search tree that is also increasing order.

## Constraints

- The list has an odd length, from `3` to `200001`, so the tree has from `1` to `100000` nodes.
- Every entry is `-1` or a node value from `1` to `10^9`. No node value repeats.
- The list is always the preorder listing of a valid binary search tree: each left subtree holds only smaller values than its node, and each right subtree only larger ones.

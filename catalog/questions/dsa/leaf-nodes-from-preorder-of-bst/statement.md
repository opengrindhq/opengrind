You are given the preorder listing of a binary search tree. The listing writes each node as its value, then the listing of its left subtree, then the listing of its right subtree. A missing child is written as `-1` and takes one place in the list.

Return the values of all leaf nodes, the nodes with no children at all, in left-to-right order. In a binary search tree that order is also sorted order.

## Constraints

- The list has an odd length, from `3` to `200001`.
- Every value other than `-1` is a node value from `1` to `10^9`, and no node value repeats.
- The list is the preorder listing of a valid binary search tree, so each left subtree holds smaller values than its node and each right subtree holds larger ones.
- The list holds at most `100000` node values.

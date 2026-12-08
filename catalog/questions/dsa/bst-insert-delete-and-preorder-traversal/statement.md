You are given a list of distinct integers `values` and an integer `target`, where `target` is one of the values.

Build a binary search tree by inserting the values one at a time, in the order given. The first value is the root. Each later value goes into the tree by the usual rule: at each node, go left if the value is smaller and right if it is larger.

Then delete the node that holds `target`:
- If it has no children, remove it.
- If it has exactly one child, that child takes its place.
- If it has two children, the smallest value in its right subtree moves up into its place, and that smallest node is removed from the right subtree.

Return the values of the resulting tree in preorder: visit a node, then its left subtree, then its right subtree. If no values are left, return an empty list.

## Constraints

- `1 <= values.length <= 2000`
- `-10^4 <= values[i] <= 10^4`
- All values in `values` are distinct.
- `target` is one of the values in `values`.

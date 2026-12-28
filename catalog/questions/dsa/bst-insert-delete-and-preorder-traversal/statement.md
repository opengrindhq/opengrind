You are given a list of distinct integers `values` and an integer `target`, which is one of the values.

First build a binary search tree. Insert the values one at a time, in the order given. The first value is the root. Each later value starts at the root and walks down: left if it is smaller than the node, right if it is larger. It becomes a new leaf at the first empty place it reaches.

Then delete the node that holds `target`:
- If it has no children, remove it.
- If it has one child, that child takes its place, with everything below it.
- If it has two children, the smallest value in its right subtree moves up into its place. That value's old node is removed by the same rules.

Return the values of the tree that is left in preorder: a node, then its left subtree, then its right subtree. If no values are left, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= values.length <= 2000`
- `-10^4 <= values[i] <= 10^4`
- All values in `values` are distinct.
- `target` is one of the values in `values`.

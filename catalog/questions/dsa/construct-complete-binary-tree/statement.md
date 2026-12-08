Given a list `values` of `n` integers, build a complete binary tree that holds them, then return its root.

Fill the tree level by level, from the top down, and left to right within each level. The first value becomes the root. The next two values become its left and right children, the next four fill the level below, and so on. The last level may be only partly filled, but its nodes stay as far left as possible.

Every value is used exactly once, and each node keeps its own value. Return the root of the tree.

## Constraints

- `1 <= values.length <= 10^5`
- `-10^9 <= values[i] <= 10^9`

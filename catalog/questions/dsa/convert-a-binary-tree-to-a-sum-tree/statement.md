You are given the root of a binary tree of integers. Change the value of every node into the sum of all the values in its left subtree and all the values in its right subtree. Use the values as they were before any change. A missing child side counts as 0.

A leaf has no children, so its value becomes 0.

Return the root of the changed tree. The shape of the tree stays the same.

## Constraints

- `1 <= number of nodes <= 10^4`
- `-10^4 <= value <= 10^4` for every node

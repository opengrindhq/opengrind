You are given the root of a binary tree in which every node has a different value, and a list `to_delete` of values to remove.

Remove every node whose value is in `to_delete`. What is left breaks apart into a forest: a set of separate trees. A node that loses its parent becomes the root of a tree of its own, and it keeps its own children.

Return the root of each tree in the forest, in any order. If every node is deleted, return an empty list. A value in `to_delete` that is not in the tree has no effect. Each root is written in the same level-order format as the input tree.

## Constraints

- `1 <= number of nodes <= 1000`
- `1 <= Node.val <= 1000`, and every value is different
- `0 <= to_delete.length <= 1000`
- The values in `to_delete` are different, and each is from `1` to `1000`

You are given the root of a binary tree in which every node has a different value, and a list `to_delete` of values to remove.

<figure data-figure="question"></figure>

Remove every node whose value is in `to_delete`. What is left is a forest: a set of separate trees. A surviving node whose parent was removed becomes the root of its own tree. A surviving node keeps each child that also survives, on the same side as before.

Return the root of each tree in the forest, in any order. If every node is removed, return an empty list. A value in `to_delete` that is not in the tree has no effect.

Trees are written in level order: top to bottom, left to right, with `null` for a missing child.

## Constraints

- `1 <= number of nodes <= 1000`
- `1 <= Node.val <= 1000`, and every value is different
- `0 <= to_delete.length <= 1000`
- The values in `to_delete` are different, and each is from `1` to `1000`

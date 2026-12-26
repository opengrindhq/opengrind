An AVL tree is a binary search tree that keeps itself balanced: at every node, the heights of the left and right subtrees differ by at most one.

You are given `values`, a list of integers that may repeat. Start with an empty AVL tree and insert the values one at a time, in the order given. On the way down from the root, a value smaller than a node's value goes left. Any other value, an equal one included, goes right.

After each insertion, restore the balance with the standard AVL insertion method, so the values and their order fix the final shape. Restoring the balance moves nodes, so a node may end up in the left subtree of a node with the same value.

Return the root of the tree after all insertions. The tests show a tree level by level, with `null` for a missing child.

<figure data-figure="question"></figure>

## Constraints

- `1 <= values.length <= 10^4`
- `1 <= values[i] <= 10^5`

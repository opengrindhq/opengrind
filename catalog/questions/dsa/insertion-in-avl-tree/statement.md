You start with an empty AVL tree. It is a binary search tree that also keeps itself balanced: at every node, the heights of the left and right subtrees differ by at most one.

You are given `values`, a list of integers. Insert them into the tree one at a time, in the order given. A value smaller than a node's value goes into that node's left subtree. Any other value, equal ones included, goes into the right subtree. After each insertion, restore the balance with the standard AVL insertion method, so the final shape is fixed by the input.

Return the root of the tree after all insertions.

## Constraints

- `1 <= values.length <= 10^4`
- `1 <= values[i] <= 10^5`

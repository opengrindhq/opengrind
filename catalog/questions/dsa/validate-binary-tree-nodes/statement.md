There are `n` nodes, numbered `0` to `n - 1`. Node `i` has a left child, `left_child[i]`, and a right child, `right_child[i]`. A value of `-1` means that side is empty.

Decide whether all `n` nodes together form exactly one binary tree: one root, every other node has exactly one parent, and every node can be reached from the root. A node that appears as both the left and the right child of the same node has two parents, not one, and a node cannot be its own child.

Return `true` if they do, and `false` otherwise.

## Constraints

- `1 <= n <= 10^4`
- `left_child` and `right_child` both have length `n`
- `-1 <= left_child[i], right_child[i] <= n - 1`

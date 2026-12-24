There are `n` nodes, numbered `0` to `n - 1`. Node `i` has a left child, `left_child[i]`, and a right child, `right_child[i]`. A value of `-1` means there is no child on that side.

Decide whether all `n` nodes together form exactly one binary tree. That means:

- There is one root, a node with no parent. It can be any of the nodes.
- Every other node has exactly one parent.
- Every node can be reached by going down from the root.

A node may be listed as its own child, or as both the left and the right child of the same node. Neither can be part of a valid tree.

Return `true` if the nodes form exactly one binary tree, and `false` otherwise. The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^4`
- `left_child` and `right_child` both have length `n`
- `-1 <= left_child[i], right_child[i] <= n - 1`

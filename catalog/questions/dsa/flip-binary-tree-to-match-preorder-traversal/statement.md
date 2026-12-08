A binary tree has `n` nodes, and its root is given. Every node holds a different value, and the values are the numbers from `1` to `n`. You are also given `voyage`, a list of `n` values: the order in which a preorder walk should visit the nodes. A preorder walk visits a node, then its left subtree, then its right subtree.

Flipping a node swaps its left and right subtrees. Choose as few nodes as possible to flip so the preorder walk matches `voyage`. Report the flipped nodes by their values, in whatever order you like.

If the walk already matches, return an empty list. If no set of flips can make the walk match, return `[-1]`.

## Constraints

- `1 <= n <= 100`, where `n` is the number of nodes and also `voyage.length`.
- Node values are unique and are exactly the numbers from `1` to `n`.
- `voyage` lists each of the numbers from `1` to `n` exactly once.

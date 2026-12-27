You are given the root of a binary tree with `n` nodes. Every node holds a different value, from `1` to `n`. You are also given `voyage`, a list of the same `n` values in the order a preorder walk should visit them. A preorder walk visits a node, then its left subtree, then its right subtree.

Flipping a node swaps its left and right subtrees. Each subtree moves whole.

<figure data-figure="question"></figure>

Flip as few nodes as possible so that the preorder walk matches `voyage`. Return the values of the flipped nodes, in any order.

If the walk already matches, return an empty list. If no set of flips makes it match, return `[-1]`.

## Constraints

- `1 <= n <= 100`, where `n` is the number of nodes and also `voyage.length`.
- Node values are unique and are exactly the numbers from `1` to `n`.
- `voyage` lists each of the numbers from `1` to `n` exactly once.

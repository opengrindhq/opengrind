You get a search tree, by its top node, and a number `k`. In a search tree, every value in a node's left side is smaller than the node's own value, and every value in its right side is larger. No two values are the same.

Return the `k`-th smallest value in the tree. The smallest value is the first, so `k = 1` asks for the smallest.

<figure data-figure="question"></figure>

## Constraints

- The tree has `n` nodes, with `1 <= k <= n <= 10^4`.
- `0 <= Node.val <= 10^4`
- Every value in the tree is different.

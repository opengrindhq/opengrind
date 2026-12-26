You are given the `root` of a binary tree. Remove exactly one edge, which splits the tree into two smaller trees. Let `A` be the sum of the node values in one of them, and `B` the sum in the other.

Any edge may be removed, not only one that touches the root. Choose the one that makes `A * B` as large as possible.

<figure data-figure="question"></figure>

Return that largest product modulo `10^9 + 7`. Choose the edge by the exact product, and take the remainder only once, at the end.

## Constraints

- the tree has `n` nodes, with `2 <= n <= 5 * 10^4`
- `1 <= Node.val <= 10^4`

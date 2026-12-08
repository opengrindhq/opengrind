You are given the root of a binary tree. Remove exactly one edge, which splits the tree into two separate trees. Each piece keeps its own nodes and the links between them. Let `A` be the sum of the node values in one piece and `B` the sum in the other.

Choose the edge that makes the product `A * B` as large as possible.

Return that largest product, taken modulo `10^9 + 7`. Find the best edge using the exact product, and reduce the result modulo `10^9 + 7` only once, at the end.

## Constraints

- the tree has `n` nodes, with `2 <= n <= 5 * 10^4`
- `1 <= Node.val <= 10^4`

A connected graph with no cycles is a tree. This one has `n` nodes numbered from `0` to `n - 1`, and every node has at most three neighbours. It is given as `n` and a list of `n - 1` edges, where each edge `[a, b]` joins nodes `a` and `b`.

Choose any node to be the root. Every other node then has one parent, the neighbour on the way to the root, and its children are its remaining neighbours. The tree is a binary tree when every node has at most two children.

Return any node that turns the tree into a binary tree when it is the root. At least one such node always exists.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- `edges` has `n - 1` entries, each `[a, b]` with `0 <= a, b < n` and `a != b`
- Every node has at most three neighbours
- The edges form one connected tree with no cycles

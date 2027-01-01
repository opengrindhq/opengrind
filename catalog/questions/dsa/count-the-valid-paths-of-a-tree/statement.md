You are given a tree with `n` nodes, labelled from `1` to `n`. `edges` lists its `n - 1` edges. Each edge is a pair of node labels and can be walked in both directions.

The path between two different nodes `a` and `b` is the list of nodes you pass on the way from `a` to `b`, including both ends. A path is valid when exactly one of its nodes has a prime label. A prime is a number above 1 that only 1 and itself divide, so 1 is not prime.

The path from `a` to `b` and the path from `b` to `a` are the same path. Count it once.

Return the number of valid paths. With a single node there are no paths, so the answer is `0`.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `edges.length == n - 1`
- Each edge joins two node labels from `1` to `n`.
- The edges form a tree: every two nodes are connected by exactly one path.

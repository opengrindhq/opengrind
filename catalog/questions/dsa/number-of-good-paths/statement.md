You are given a tree of `n` nodes, numbered `0` to `n - 1`. Node `i` holds the value `vals[i]`. Each edge `[a, b]` joins nodes `a` and `b`.

A good path is a path between two nodes that follows both rules:

- Its two end nodes hold the same value.
- No node on the path holds a bigger value than the ends.

<figure data-figure="question"></figure>

A single node is a good path by itself. A path and its reverse count as one.

Return the number of good paths.

## Constraints

- `n == vals.length`
- `1 <= n <= 3 * 10^4`
- `0 <= vals[i] <= 10^5`
- `edges.length == n - 1`
- `edges[i] == [a, b]`, with `0 <= a, b < n` and `a != b`
- The edges form a tree: there is exactly one path between any two nodes.

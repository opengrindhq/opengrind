You are given a tree, meaning every two nodes are joined by exactly one route and no route loops back on itself. The nodes are labelled `0` through `n - 1`. Node `i` holds the value `vals[i]`, and each edge `[a, b]` joins nodes `a` and `b`.

A good path is a path through the tree from one node to another, visiting no node twice, that meets both of these rules:

- The two end nodes hold the same value.
- Every node on the path, including the ends, holds a value no bigger than that shared value.

Every single node counts as a good path by itself. A path and the same path walked in reverse count only once.

Return the number of good paths.

## Constraints

- `n == vals.length`
- `1 <= n <= 3 * 10^4`
- `0 <= vals[i] <= 10^5`
- `edges.length == n - 1`
- Each edge has exactly two nodes, `0 <= a < n` and `0 <= b < n`, with `a != b`.
- The edges form a tree.

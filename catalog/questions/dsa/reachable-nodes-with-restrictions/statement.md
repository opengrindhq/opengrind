There is an undirected tree with `n` nodes, labelled from `0` to `n - 1`. It has `n - 1` edges. Edge `i` is given as `edges[i] = [a, b]`, which joins nodes `a` and `b`.

Some nodes are restricted. A walk may never step onto a restricted node. Node 0 is never restricted.

Return how many nodes can be reached from node 0 without stepping onto a restricted node. Node 0 counts itself.

## Constraints

- `2 <= n <= 10^5`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= a, b < n` and `a != b` for each edge `[a, b]`
- The edges form a tree.
- `1 <= restricted.length < n`
- `1 <= restricted[i] < n`
- All the values in `restricted` are different.

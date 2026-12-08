There is an undirected graph with `n` nodes numbered from `0` to `n - 1`. `vals[i]` is the value of node `i`. Each entry `edges[i] = [a, b]` joins nodes `a` and `b` with an edge.

A star is a centre node together with some of its neighbours, using only the edges from the centre to those neighbours. A star may have no neighbours at all, in which case it is just the centre. A star may use at most `k` edges.

The sum of a star is the total value of every node in it: the centre plus the neighbours it takes.

Return the largest sum that any star can have.

## Constraints

- `n == vals.length`
- `1 <= n <= 10^5`
- `-10^4 <= vals[i] <= 10^4`
- `0 <= edges.length <= min(n * (n - 1) / 2, 10^5)`
- `edges[i].length == 2`
- `0 <= a, b <= n - 1` and `a != b` for every edge `[a, b]`
- Each pair of nodes is joined by at most one edge.
- `0 <= k <= n - 1`

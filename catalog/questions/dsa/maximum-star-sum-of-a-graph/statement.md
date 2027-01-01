You are given an undirected graph with `n` nodes, numbered from `0` to `n - 1`. `vals[i]` is the value of node `i`, and it can be negative. Each `edges[i] = [a, b]` joins nodes `a` and `b`.

A star is one centre node together with some of the nodes joined to it. It uses one edge for each of those neighbours, and it may use at most `k` edges. It may also take no neighbours at all, and then it is just the centre.

The sum of a star is the value of its centre plus the values of the neighbours it takes.

Return the largest sum that any star in the graph can have.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `n == vals.length`
- `1 <= n <= 10^5`
- `-10^4 <= vals[i] <= 10^4`
- `0 <= edges.length <= min(n * (n - 1) / 2, 10^5)`
- `edges[i].length == 2`
- `0 <= a, b <= n - 1` and `a != b` for every edge `[a, b]`
- Each pair of nodes is joined by at most one edge.
- `0 <= k <= n - 1`

You get a directed graph with `n` nodes, numbered from 0 to `n - 1`. `edges[i]` is `[from, to, weight]`: a one-way edge that goes from `from` to `to` and costs `weight`.

You are also given three different nodes: `src1`, `src2` and `dest`. Choose a set of edges so that, using only the chosen edges:

- `dest` can be reached from `src1`, and
- `dest` can be reached from `src2`.

The cost of a set is the total weight of its edges. An edge that both routes use is counted once.

Return the lowest possible cost, or `-1` if no such set exists.

<figure data-figure="question"></figure>

Several edges may go from one node to the same other node.

## Constraints

- `3 <= n <= 10^5`
- `0 <= edges.length <= 10^5`
- `edges[i].length == 3`
- `0 <= from, to, src1, src2, dest <= n - 1`, and `from != to`
- `src1`, `src2` and `dest` are pairwise different.
- `1 <= weight <= 10^5`

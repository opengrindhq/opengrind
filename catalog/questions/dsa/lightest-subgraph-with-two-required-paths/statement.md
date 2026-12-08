You get a directed graph with `n` nodes, numbered from 0 to `n - 1`. `edges[i]` is `[from, to, weight]`: a one-way edge that goes from `from` to `to` and costs `weight`.

You are also given three different nodes: `src1`, `src2` and `dest`. Choose a set of edges so that `dest` can be reached from `src1` using only the chosen edges, and also reached from `src2` using only the chosen edges. The cost of a set is the total weight of its edges.

Several edges may join the same pair of nodes.

Return the lowest possible cost, or `-1` if no such set exists.

## Constraints

- `3 <= n <= 10^5`
- `0 <= edges.length <= 10^5`
- `edges[i].length == 3`
- `0 <= from, to, src1, src2, dest <= n - 1`, and `from != to`
- `src1`, `src2` and `dest` are pairwise different.
- `1 <= weight <= 10^5`

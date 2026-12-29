You are given a directed graph with `n` nodes, numbered from 0 to `n - 1`. Edge `k` goes one way, from node `edges[k][0]` to node `edges[k][1]`, and has a security level `edges[k][2]`.

You choose one whole number `S`, your clearance. It lets you use every edge whose level is less than `S`, and no others.

<figure data-figure="question"></figure>

Return the smallest clearance `S` that lets you travel from node `u` to node `v`. If no clearance does, return -1.

`S` may be higher than any level in the graph, so the answer can be as large as `10^9 + 1`.

## Constraints

- `2 <= n <= 10^5`
- `1 <= edges.length <= 5 * 10^4`
- `edges[k]` has exactly three values: `[from, to, level]`
- `0 <= from, to < n`
- `0 <= level <= 10^9`
- `0 <= u, v < n` and `u != v`
- Edges may repeat, form cycles, or be self-loops.

You are given a directed graph with `n` nodes, numbered from 0 to `n - 1`. Edge `k` goes from `edges[k][0]` to `edges[k][1]` and has a security level `edges[k][2]`.

You may travel along an edge only if its security level is less than a clearance `S` that you choose.

Return the smallest whole-number clearance `S` that lets you travel from node `u` to node `v` using only such edges. `S` is not limited to the range of edge levels, so it can be as large as `10^9 + 1`. If no clearance lets you get from `u` to `v`, return -1.

## Constraints

- `2 <= n <= 10^5`
- `1 <= edges.length <= 5 * 10^4`
- `edges[k]` has exactly three values: `[from, to, level]`
- `0 <= from, to < n`
- `0 <= level <= 10^9`
- `0 <= u, v < n` and `u != v`
- Edges may repeat, form cycles, or be self-loops.

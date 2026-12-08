You are given `n` nodes numbered from `0` to `n - 1`, and a directed graph with weighted edges. `edges[i] = [Ai, Bi, Wi]` is a directed edge that runs from `Ai` to `Bi` and weighs `Wi`. You are also given an integer `threshold`.

Remove any number of edges, possibly none, so that all three rules hold:

- Node `0` must be reachable from every other node: for each node `u` other than `0`, some directed path leads from `u` to node `0`.
- The heaviest edge that remains should be as light as possible.
- Each node keeps at most `threshold` outgoing edges.

Return the smallest possible weight of the heaviest remaining edge. If no set of edges meets all three rules, return `-1`.

## Constraints

- `2 <= n <= 10^5`
- `1 <= threshold <= n - 1`
- `1 <= edges.length <= 10^5`
- `edges[i].length == 3`
- `0 <= Ai, Bi < n` and `Ai != Bi`
- `1 <= Wi <= 10^6`

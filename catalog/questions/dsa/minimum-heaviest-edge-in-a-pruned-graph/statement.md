You are given a directed graph with `n` nodes, numbered from `0` to `n - 1`. Each edge `[a, b, w]` in `edges` goes one way, from node `a` to node `b`, and has weight `w`. Two edges may join the same pair of nodes. You are also given an integer `threshold`.

Remove any number of edges, possibly none, so that:

- every other node can still reach node `0` by following edges in their direction, and
- each node, node `0` included, has at most `threshold` outgoing edges left.

Among all the ways to do this, make the heaviest edge that remains as light as possible. Return its weight, or `-1` if no way meets both rules.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- `1 <= threshold <= n - 1`
- `1 <= edges.length <= 10^5`
- `edges[i].length == 3`
- `0 <= a, b < n` and `a != b`
- `1 <= w <= 10^6`

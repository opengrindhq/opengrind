Given an undirected graph with `n` nodes numbered from 1 to `n`, and a list of `edges` where each edge `[a, b]` joins nodes `a` and `b`.

A cover is a set of nodes such that every edge has at least one of its two ends in the set. Return the size of the smallest cover.

Every edge joins two different nodes, and no pair of nodes appears twice. Nodes with no edges need not be in the cover.

## Constraints

- `1 <= n <= 24`
- `0 <= edges.length <= 60`
- Each `edges[i]` holds exactly two values, `a` and `b`, with `1 <= a, b <= n` and `a != b`
- No pair of nodes appears twice in `edges`, in either order

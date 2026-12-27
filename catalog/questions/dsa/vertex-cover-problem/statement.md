You are given an undirected graph with `n` nodes, numbered from 1 to `n`. Each entry `[a, b]` of `edges` joins nodes `a` and `b`.

A cover is a set of nodes such that every edge has at least one of its two ends in the set. Return the size of the smallest cover.

The graph may be in several pieces, and some nodes may have no edges. If there are no edges at all, return `0`.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 24`
- `0 <= edges.length <= 60`
- `edges[i] = [a, b]`, with `1 <= a, b <= n` and `a != b`
- No pair of nodes appears twice in `edges`, in either order.

You are given a directed graph with `n` nodes, numbered 1 to `n`, and a list of directed edges. Each edge `[a, b]` goes from node `a` to node `b`. The graph has no cycles.

Given a source node `source`, count the ways to reach every node from `source`. A way is a path that starts at `source` and follows edges in their direction. The path that uses no edges counts as one way to reach `source` itself. Two ways are different if they end at different nodes or use different edges. Nodes that `source` cannot reach have no ways.

Return the total number of ways over all nodes, taken modulo 1000000007.

## Constraints

- `1 <= n <= 100000`
- `0 <= edges.length <= 200000`
- Each edge is `[a, b]` with `1 <= a, b <= n`, and each pair `a` to `b` appears at most once.
- The graph has no cycles.
- `1 <= source <= n`

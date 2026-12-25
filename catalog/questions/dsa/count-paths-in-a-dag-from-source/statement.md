You are given a directed graph with `n` nodes, numbered 1 to `n`, and a list of directed edges. Each edge `[a, b]` goes from node `a` to node `b`. The graph has no cycles.

A path starts at the node `source` and follows edges in their direction. It may stop at any node. The path with no edges stops at `source` itself. Two paths are different if they use different edges.

<figure data-figure="question"></figure>

The number of ways to reach a node is the number of different paths that stop there. A node that `source` cannot reach has 0 ways.

Return the total number of ways over all nodes, modulo 1000000007.

## Constraints

- `1 <= n <= 100000`
- `0 <= edges.length <= 200000`
- Each edge is `[a, b]` with `1 <= a, b <= n`, and each pair `a` to `b` appears at most once.
- The graph has no cycles.
- `1 <= source <= n`

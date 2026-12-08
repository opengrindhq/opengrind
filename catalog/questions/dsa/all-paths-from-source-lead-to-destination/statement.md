There are `n` nodes, numbered from `0` to `n - 1`. Each road is a pair `[a, b]` that runs one way, from node `a` to node `b`. You are given the roads, a `source` node and a `destination` node.

A walk starts at `source` and follows roads one after another. A walk stops only when it reaches a node with no road leaving it.

Return `true` when all roads from `source` lead to `destination`. That means:

- At least one walk from `source` exists, and it stops at a node with no road leaving it.
- Every walk from `source` that stops does so at `destination`.
- No walk from `source` goes on forever.

If `source` has no road leaving it, the walk made of just `source` is a walk that stops there. So when `source` equals `destination` and nothing leaves it, the answer is `true`.

Otherwise return `false`.

## Constraints

- `1 <= n <= 10^4`
- `0 <= edges.length <= 10^4`
- Each road `edges[i]` holds two node numbers, `a` then `b`, each from `0` to `n - 1`
- `0 <= source, destination <= n - 1`

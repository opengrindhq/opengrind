There are `n` nodes, numbered from `0` to `n - 1`. Each road is a pair `[a, b]` that runs one way, from node `a` to node `b`. You are given the roads as `edges`, a `source` node and a `destination` node.

<figure data-figure="question"></figure>

A walk starts at `source` and follows roads one after another. It must keep going while the node it is on has a road out, and it stops only at a node with no road out.

Return `true` when every walk from `source` stops, and always at `destination`. Return `false` when some walk stops at another node, or some walk can go on forever.

If `source` has no road out, its only walk stops there at once. So the answer is then `true` only when `source` equals `destination`.

A road may lead from a node back to itself, and some nodes may be out of reach of `source`.

## Constraints

- `1 <= n <= 10^4`
- `0 <= edges.length <= 10^4`
- Each road `edges[i]` holds two node numbers, `a` then `b`, each from `0` to `n - 1`
- `0 <= source, destination <= n - 1`

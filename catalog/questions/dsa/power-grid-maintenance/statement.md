The network has `c` nodes labelled 1 through `c`. Each listed pair is a two-way link between two nodes. Nodes that are linked, directly or through other nodes, belong to the same cluster. A pair may appear more than once.

Operations are processed in order. Each operation is `[t, x]`:
- `[1, x]` is a lookup. If node `x` is still active, the reply is `x`. Otherwise the reply is the lowest-labelled active node in x's cluster, or `-1` when that cluster has no active node left.
- `[2, x]` deactivates node `x` for every later operation.

Return one reply per lookup, in input order. Deactivation operations produce nothing.

## Constraints

- `1 <= c <= 100000`
- `0 <= connections.length <= 100000`, and each connection is `[a, b]` with `1 <= a, b <= c` and `a != b`
- `1 <= queries.length <= 100000`, and each query is `[t, x]` with `t` equal to 1 or 2 and `1 <= x <= c`

There is a tree with `n` nodes, numbered 0 to `n - 1`. Each edge joins two nodes and has a weight. The distance between two nodes is the sum of the weights of the edges on the only path between them.

You get `queries`, a list of rows `[type, x, y, w]`. Apply them in order:
- Type 1 sets the weight of the edge between `x` and `y` to `w`. That edge always exists.
- Type 2 asks for the distance from `x` to `y` at that moment. `x` and `y` may be the same node. `w` is 0 and is ignored.

The picture shows the first example.

<figure data-figure="question"></figure>

Return the sum of all type 2 answers. If there are no type 2 queries, return 0. The sum can reach about `10^14`, so use a 64-bit integer.

## Constraints

- `2 <= n <= 100000`
- `edges` has `n - 1` rows, each `[u, v, w]`, and together they form a tree on nodes 0 to n - 1
- `0 <= w <= 10000` for every edge and every type 1 query
- `0 <= x, y < n` in every query
- `1 <= len(queries) <= 100000`
- each query is `[1, x, y, w]` or `[2, x, y, 0]`

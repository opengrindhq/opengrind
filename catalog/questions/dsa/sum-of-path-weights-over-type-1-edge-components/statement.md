You are given a tree with `n` vertices, numbered from 1 to `n`. Each row of `edges` is `[u, v, type, weight]`: an edge that joins `u` and `v`, has type 0 or 1, and has a weight.

A pair of vertices `(i, j)` with `i < j` is good when the path between them uses only type 1 edges. The weight of a path is the sum of the weights of its edges.

Add up the path weights of all good pairs. Return the sum modulo `10^9 + 7`. If there is no good pair, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `edges` has `n - 1` rows, and they form a tree on the vertices 1 to `n`
- `1 <= u, v <= n`
- `type` is 0 or 1
- `0 <= weight <= 1000`

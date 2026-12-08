You are given a tree with `n` vertices, numbered 1 to `n`. Every edge joins two vertices, has a type that is 0 or 1, and has a weight.

A pair of vertices `(i, j)` with `i < j` is good when the path between `i` and `j` uses only type 1 edges. The weight of a path is the sum of the weights of its edges.

Return the sum of the path weights over all good pairs, modulo `10^9 + 7`.

The input is `n` and `edges`. Each row of `edges` is `[u, v, type, weight]`.

## Constraints

- `1 <= n <= 10^5`
- `edges` has `n - 1` rows and they form a tree on the vertices 1 to `n`
- `1 <= u, v <= n`
- `type` is 0 or 1
- `0 <= weight <= 1000`

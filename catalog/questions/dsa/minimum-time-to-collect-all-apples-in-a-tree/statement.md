A tree has `n` vertices, numbered from 0 to n - 1. It has `n - 1` edges, and every vertex can be reached from every other one.

Some vertices hold an apple. You start at vertex 0. You must visit every vertex that holds an apple, then return to vertex 0. Walking across one edge takes one second, in either direction.

You are given `n`, the list of edges (each edge is a pair `[a, b]` joining two vertices), and `has_apple`, where `has_apple[i]` is true when vertex `i` holds an apple. Return the fewest seconds needed. If there are no apples, the answer is 0.

## Constraints

- `1 <= n <= 10^5`
- `edges.length == n - 1`
- `edges[i]` is `[a, b]` with `0 <= a < b <= n - 1`
- `has_apple.length == n`

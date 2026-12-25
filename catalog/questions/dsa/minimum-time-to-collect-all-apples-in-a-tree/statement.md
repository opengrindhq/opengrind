A tree is a set of vertices joined by edges, with exactly one path between any two vertices. This one has `n` vertices, numbered from `0` to `n - 1`.

Some vertices hold an apple. You start at vertex 0, visit every vertex that holds an apple, and return to vertex 0. Crossing an edge takes one second, in either direction, every time you cross it.

<figure data-figure="question"></figure>

You are given `n`, the list `edges`, where each `[a, b]` joins vertices `a` and `b`, and the list `has_apple`, where `has_apple[i]` is true when vertex `i` holds an apple. Vertex 0 may hold one too.

Return the fewest seconds needed. If there is nothing to collect, or the only apple is at vertex 0, return 0.

## Constraints

- `1 <= n <= 10^5`
- `edges.length == n - 1`
- `0 <= a < b <= n - 1` for every edge `[a, b]`
- `has_apple.length == n`
- The edges form a tree. They come in no particular order.

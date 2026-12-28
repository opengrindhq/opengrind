You are given a directed graph with `n` nodes, numbered 1 to `n`, and a list of edges. Edge `[u, v, w]` goes from node `u` to node `v`, in that direction only, and costs `w` to cross.

You have one discount coupon. You may spend it on at most one edge of your walk. That edge then costs `w // 2`, half of `w` rounded down.

Return the least total cost of a walk from node 1 to node `n`. Node `n` can always be reached from node 1.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100000`
- `1 <= edges.length <= 200000`
- Each edge is `[u, v, w]` with `1 <= u <= n`, `1 <= v <= n`, `u != v`, and `1 <= w <= 1000000`
- Two nodes may have more than one edge between them.
- The answer can be larger than a 32-bit integer holds.

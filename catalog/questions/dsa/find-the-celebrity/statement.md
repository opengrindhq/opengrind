Suppose `n` people are at a party, labelled `0` to `n - 1`. A celebrity is someone whom everyone else knows, and who knows nobody else. There is at most one celebrity.

You are given an `n` by `n` matrix `graph`. `graph[a][b]` is `1` when person `a` knows person `b`, and `0` otherwise. Each person knows themselves, so `graph[a][a]` is always `1`.

Return the celebrity's label, or `-1` if there is no celebrity.

## Constraints

- `n == graph.length == graph[i].length`
- `2 <= n <= 100`
- `graph[i][j]` is `0` or `1`.
- `graph[i][i]` is `1`.

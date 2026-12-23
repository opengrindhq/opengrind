There are `n` people at a party, labelled `0` to `n - 1`. A celebrity is a person everyone else knows, who knows nobody else. There is at most one.

You are given an `n` by `n` matrix `graph`. `graph[a][b]` is `1` when person `a` knows person `b`, and `0` when they don't. Person `a` may know `b` without `b` knowing `a`. Everyone knows themselves, so `graph[a][a]` is always `1`.

Return the celebrity's label, or `-1` if there is no celebrity.

<figure data-figure="question"></figure>

## Constraints

- `n == graph.length == graph[i].length`
- `2 <= n <= 100`
- `graph[i][j]` is `0` or `1`.
- `graph[i][i]` is `1`.

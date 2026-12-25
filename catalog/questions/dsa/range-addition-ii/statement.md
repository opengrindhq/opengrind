A grid has `m` rows and `n` columns, numbered from 0. Every cell starts at `0`.

You are given a list of operations, `ops`. Each operation `[a, b]` adds `1` to every cell in the first `a` rows and the first `b` columns. That is every cell `(r, c)` with `0 <= r < a` and `0 <= c < b`.

<figure data-figure="question"></figure>

Return how many cells hold the largest value in the grid after all the operations. If `ops` is empty, every cell still holds `0`, so all of them count.

## Constraints

- `1 <= m, n <= 40000`
- `0 <= len(ops) <= 10000`
- Each operation is a pair `[a, b]` with `1 <= a <= m` and `1 <= b <= n`. The same pair can appear more than once.

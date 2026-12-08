A grid has `m` rows and `n` columns, with every entry initialized to `0`.

You are given a list of operations `ops`, where each element `[a, b]` updates the grid: every cell `(r, c)` satisfying `0 <= r < a` and `0 <= c < b` has its value incremented by `1`.

Return the number of cells that contain the maximum value in the grid after all operations have been applied. If `ops` is empty, every cell is still `0`, so every cell holds the maximum.

## Constraints

- `1 <= m, n <= 40000`
- `0 <= len(ops) <= 10000`
- Each operation in `ops` has length `2`
- `1 <= a <= m` and `1 <= b <= n` for every `[a, b]` in `ops`

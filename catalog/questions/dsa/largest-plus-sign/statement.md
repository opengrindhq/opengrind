You get a square grid with `n` rows and `n` columns. Every cell holds `1` except the cells listed in `mines`, which hold `0`. Each mine is a pair `[row, col]`, with both numbers counted from `0`.

A plus sign of order `k` has a centre cell holding `1`, and four arms that run up, down, left and right from it. Each arm is `k - 1` cells long, stays inside the grid, and every cell of every arm must hold `1`. A lone cell holding `1` is therefore a plus sign of order `1`.

Return the largest order of a plus sign that fits in the grid. If no cell holds `1`, return `0`.

## Constraints

- `1 <= n <= 500`
- `1 <= mines.length <= 5000`
- `0 <= row, col < n`
- All the pairs `[row, col]` are unique.

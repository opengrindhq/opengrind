You get a square grid with `n` rows and `n` columns, both counted from `0`. Every cell holds `1`, except the cells listed in `mines`, which hold `0`. Each mine is a pair `[row, col]`.

A plus sign of order `k` is a centre cell with four arms, going up, down, left and right. Each arm is `k - 1` cells long. The centre and every cell of the arms must be inside the grid and hold `1`. So a single cell that holds `1` is a plus sign of order `1`. Cells outside the plus sign may hold anything.

The picture shows the grid of the first example, and plus signs of orders 1, 2 and 3.

<figure data-figure="question"></figure>

Return the largest order of a plus sign that fits in the grid. If every cell holds `0`, return `0`.

## Constraints

- `1 <= n <= 500`
- `1 <= mines.length <= 5000`
- `0 <= row, col < n`
- All the pairs `[row, col]` are different.

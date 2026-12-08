A chocolate bar is a grid of unit squares with `n` rows and `m` columns.

You may cut any piece you hold along one of its full grid lines. A horizontal cut runs across the whole width of the piece and separates its top part from its bottom part. A vertical cut runs down the whole height of the piece and separates its left part from its right part. A cut costs the square of its length: the square of the width for a horizontal cut, and the square of the height for a vertical cut.

You may throw away any piece at any time. When you stop, each piece you keep counts as its number of unit squares, and you need exactly `k` squares in total.

Return the least total cost of cuts that leaves exactly `k` squares. Each call answers one bar.

## Constraints

- `1 <= n <= 8`
- `1 <= m <= 8`
- `1 <= k <= n * m`

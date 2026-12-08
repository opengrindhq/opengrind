A `k` by `k` magic square is a block of `k` rows and `k` columns in which every row sum, every column sum, and the sums of both diagonals are all equal. Values may repeat. Every single cell counts as a magic square of size 1.

You get an `m` by `n` grid of integers. A magic square has to be a block that already sits in the grid: it is taken as it stands, and it may not be rotated or flipped.

Return the largest `k` for which the grid contains a `k` by `k` magic square.

## Constraints

- `1 <= m, n <= 50`
- `1 <= grid[i][j] <= 10^6`

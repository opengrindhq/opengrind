You are given a grid `mat` of integers with `m` rows and `n` columns, and an integer `threshold`. No number in the grid is negative.

A square is a block of neighbouring cells with as many rows as columns. Its side length is that number of rows.

Return the largest side length of a square whose cells add up to at most `threshold`. A sum equal to `threshold` is allowed. If no square fits, return 0.

<figure data-figure="question"></figure>

## Constraints

- `m == mat.length`
- `n == mat[i].length`
- `1 <= m, n <= 300`
- `0 <= mat[i][j] <= 10^4`
- `0 <= threshold <= 10^5`

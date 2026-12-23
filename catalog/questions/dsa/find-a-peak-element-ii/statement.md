You are given a grid of integers `mat` with `m` rows and `n` columns. A cell is a peak when it is larger than every cell touching it: above, below, left and right. Cells outside the grid count as `-1`, so an edge cell only has to beat the neighbours it has.

Two touching cells are never equal.

Find any peak and return its position as `[row, column]`, both counted from 0. If there are several peaks, any one is accepted.

The picture shows two of the peaks in the fourth example.

<figure data-figure="question"></figure>

Your solution must run in `O(m log n)` or `O(n log m)` time.

## Constraints

- `m == mat.length`
- `n == mat[i].length`
- `1 <= m, n <= 500`
- `1 <= mat[i][j] <= 10^5`
- No two touching cells are equal.

You are given a grid `mat` with `m` rows and `n` columns, and a number `threshold`. A square piece of the grid is a block of cells with the same number of rows and columns. Its side length is the number of cells along one edge, so a block of 3 rows and 3 columns has side length 3.

Find the largest side length of a square piece whose cells add up to at most `threshold`. Return that side length. If no square piece fits, return 0.

## Constraints

- `m == mat.length`
- `n == mat[i].length`
- `1 <= m, n <= 300`
- `0 <= mat[i][j] <= 10^4`
- `0 <= threshold <= 10^5`

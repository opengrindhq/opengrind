In a matrix of numbers `mat` with `m` rows and `n` columns, a position is a peak when its number exceeds all existing orthogonal neighbors (up, down, left, right). Assume cells past the grid boundary hold `-1`.

No two touching cells hold the same value.

Find any peak and return its row and column indices as a pair `[r, c]`, both counted from 0. When several peaks exist, any one of them is accepted.

Time is limited: the work must be at most `O(n log(m))`, or alternatively `O(m log(n))`.

## Constraints

- `m == mat.length`
- `n == mat[i].length`
- `1 <= m, n <= 500`
- `1 <= mat[i][j] <= 10^5`
- No two adjacent cells are equal.

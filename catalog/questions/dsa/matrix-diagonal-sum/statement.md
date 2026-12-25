You get a square grid of whole numbers, `mat`, with `n` rows and `n` columns. It has two diagonals:

- The first runs from the top-left corner to the bottom-right corner.
- The second runs from the top-right corner to the bottom-left corner.

Return the sum of every value that lies on either diagonal. When `n` is odd, the middle cell lies on both. Count it only once.

The picture below shows the second example, with both diagonals tinted.

<figure data-figure="question"></figure>

## Constraints

- `n == mat.length == mat[i].length`
- `1 <= n <= 100`
- `0 <= mat[i][j] <= 100`

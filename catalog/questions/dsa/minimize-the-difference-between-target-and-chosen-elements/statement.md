You get a grid of positive integers, `mat`, and a positive integer `target`.

Take exactly one number from every row and add them up. The gap is the absolute difference between this total and `target`, so a total above the target counts the same as one below it.

Return the smallest gap you can get.

The picture shows the first example.

<figure data-figure="question"></figure>

A row may hold the same number more than once, and rows may have different lengths.

## Constraints

- `1 <= mat.length <= 70`
- `1 <= mat[i].length <= 70`
- `1 <= mat[i][j] <= 70`
- `1 <= target <= 800`

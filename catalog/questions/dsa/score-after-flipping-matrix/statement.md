A grid of `0`s and `1`s has `m` rows and `n` columns. In one move, pick a whole row or a whole column and flip every value in it: each `0` becomes `1`, and each `1` becomes `0`. Make as many moves as you like, including none.

Read each row as a binary number, with its first column as the most significant digit. The score of the grid is the sum of these numbers.

Return the highest score you can reach.

The picture below shows the first example. With three columns, a `1` is worth 4, 2 or 1, depending on its column.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 20`
- Every value is `0` or `1`.

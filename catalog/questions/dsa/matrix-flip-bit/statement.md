You are given a square matrix with `n` rows and `n` columns. Each cell holds 0 or 1.

Every 0 in the original matrix flips each 1 in its row and each 1 in its column. To flip a 1 is to turn it into a 0.

- A 1 that became 0 by flipping does not flip anything itself.
- Each cell flips at most once, even when several zeros reach it.

<figure data-figure="question"></figure>

Return how many cells flip in total. The answer is 0 when the matrix is empty.

## Constraints

- `0 <= n <= 100`
- Each row has `n` values, and each value is 0 or 1.

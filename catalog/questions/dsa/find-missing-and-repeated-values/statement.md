You get a square grid, `grid`, with `n` rows and `n` columns. Its cells hold integers from 1 to `n * n`, in any order.

Every number in that range should appear exactly once, but one number appears twice, so another does not appear at all.

Return the two numbers as `[repeated, missing]`, in that order.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 50`, where `n` is the number of rows and each row has `n` cells
- `1 <= grid[i][j] <= n * n`
- Exactly one number appears twice, exactly one number from 1 to `n * n` is absent, and every other number appears once

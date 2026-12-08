You get a square grid with `n` rows and `n` columns. Its cells hold whole numbers from 1 to `n` times `n`.

Every number in that range should appear exactly once. Two numbers break the rule. One number appears twice, and another number does not appear at all.

Return both numbers as `[repeated, missing]`, where `repeated` is the number that appears twice and `missing` is the number that is absent.

## Constraints

- `2 <= n <= 50`, where `n` is the number of rows and each row has `n` cells
- `1 <= grid[i][j] <= n * n`
- Exactly one number appears twice and exactly one number from 1 to `n * n` is absent

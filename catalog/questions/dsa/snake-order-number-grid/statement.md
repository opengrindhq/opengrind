Given an integer `n`, build a grid with `n` rows and `n` columns. Fill it with the numbers 1 to `n * n` in snake order. The top row holds 1 to `n` from left to right. The second row holds the next `n` numbers from right to left. The rows keep changing direction like this down to the bottom row.

<figure data-figure="question"></figure>

Return the grid as a list of `n` strings, one per row, with the top row first. Put a single space between the numbers in a row, and none at the end.

## Constraints

- `1 <= n <= 100`

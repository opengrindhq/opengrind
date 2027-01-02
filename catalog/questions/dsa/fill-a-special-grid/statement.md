You are given an integer `n`. Fill a square grid of `2^n` rows and `2^n` columns with the integers from `0` to `4^n - 1`, using each one exactly once.

Cut the grid into four equal quarters. Their values must follow this order:

1. Every value in the top-right quarter is smaller than every value in the bottom-right quarter.
2. Every value in the bottom-right quarter is smaller than every value in the bottom-left quarter.
3. Every value in the bottom-left quarter is smaller than every value in the top-left quarter.

Each quarter must follow the same rule on its own four quarters, and so on down to single cells. A single cell always follows the rule.

Return the grid as a list of rows, top row first. Exactly one grid follows the rule for each `n`.

The picture below shows the finished grid for `n = 2`.

<figure data-figure="question"></figure>

## Constraints

- `0 <= n <= 8`

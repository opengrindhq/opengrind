A row of `n` houses is to be painted. The houses are numbered from `0` to `n - 1`, and `n` is even. Each house gets one of three colours, numbered 1 to 3.

You are given `cost`, with one row for each house. Painting house `i` in colour `j + 1` costs `cost[i][j]`.

The painting must follow two rules:

- Two houses next to each other have different colours.
- Two houses at the same distance from the two ends have different colours. These mirror pairs are house `i` and house `n - 1 - i`.

<figure data-figure="question"></figure>

Return the least total cost of a painting that follows both rules.

## Constraints

- `2 <= n <= 10^5`
- `n` is even
- `cost` has exactly `n` rows of 3 integers
- `0 <= cost[i][j] <= 10^5`

A row of `n` houses stands in a straight line, numbered from `0` to `n - 1`. Each house gets one of three paint colours, numbered 1 to 3. Painting house `i` in colour `j + 1` costs `cost[i][j]`.

The row must follow two rules:

- Two houses that stand next to each other must have different colours.
- Two houses at the same distance from the two ends must have different colours. House `i` and house `n - 1 - i` form such a pair.

Return the least total cost of a painting that follows both rules.

## Constraints

- `2 <= n <= 10^5`
- `n` is even.
- `cost.length == n`
- `cost[i].length == 3`
- `0 <= cost[i][j] <= 10^5`

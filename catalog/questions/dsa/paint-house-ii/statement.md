A street has `n` houses in a row, and there are `k` paint colors. The cost of painting depends on both the house and the color.

You are given `costs`, with one row for each house. `costs[i][j]` is the cost of painting house `i` in color `j`.

<figure data-figure="question"></figure>

Give every house one color so that no two houses next to each other have the same color. Return the least total cost.

Aim for O(n × k) time.

## Constraints

- `1 <= n <= 100`, where `n` is the number of rows in `costs`.
- `2 <= k <= 20`, where `k` is the number of values in every row.
- `1 <= costs[i][j] <= 20`

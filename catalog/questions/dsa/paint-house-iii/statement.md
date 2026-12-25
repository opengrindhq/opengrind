There are `m` houses in a row. Each one must have one of `n` colours, numbered 1 to `n`. Some houses already have a colour. They keep it, at no cost.

You are given:

- `houses`: the colour of each house, or `0` if it is not painted yet.
- `cost`: one row for each house. `cost[i][j]` is the price of painting house `i` in colour `j + 1`. A house that already has a colour is never charged.
- `target`: the number of neighborhoods the finished row must have.

A neighborhood is a longest stretch of houses side by side in one colour. The colours `3, 3, 1, 2, 2, 2` make three neighborhoods.

<figure data-figure="question"></figure>

Give every unpainted house a colour so that the row has exactly `target` neighborhoods. Return the least total price. If no painting gives exactly `target` neighborhoods, return `-1`.

## Constraints

- `1 <= m <= 100`, where `m` is the number of houses and of rows in `cost`.
- `1 <= n <= 20`, where `n` is the number of prices in every row.
- `1 <= target <= 100`. It can be more than `m`.
- `0 <= houses[i] <= n`
- `1 <= cost[i][j] <= 10^4`

A row of `m` houses needs painting. Each house gets one of `n` colours, numbered 1 to `n`. Some houses already have a colour. They keep it and cost nothing. A house that is not painted yet is marked `0`, and it can take any colour.

A neighborhood is a maximal group of neighbouring houses that share a colour. For example, the colours `3, 3, 1, 2, 2, 2` make three neighborhoods.

You are given:

- `houses`: the colour of each house, or `0` if it is not painted yet.
- `cost`: an `m` by `n` matrix. `cost[i][j]` is the price of painting house `i` with colour `j + 1`. Houses that are already painted are not charged.
- `target`: the number of neighborhoods the finished row must have.

Paint every unpainted house so that the row has exactly `target` neighborhoods. Return the least total price of the houses you paint. If no painting gives exactly `target` neighborhoods, return `-1`.

## Constraints

- `m == houses.length == cost.length`
- `n == cost[i].length`
- `1 <= m <= 100`
- `1 <= n <= 20`
- `1 <= target <= m`
- `0 <= houses[i] <= n`
- `1 <= cost[i][j] <= 10^4`

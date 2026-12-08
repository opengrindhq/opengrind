A country has `n` cities, numbered from 0 to `n - 1`, joined by two-way roads. `roads[i] = [a, b]` means there is a road between cities `a` and `b`.

Give each city a value from 1 to `n`, using every value exactly once. A road's importance is the total of the values at its two ends. The total importance is the sum of the importance of all roads.

Return the largest total importance that any assignment of values can reach.

## Constraints

- `2 <= n <= 5 * 10^4`
- `1 <= roads.length <= 5 * 10^4`
- `roads[i].length == 2`
- `0 <= roads[i][0], roads[i][1] <= n - 1`
- `roads[i][0] != roads[i][1]`
- No two roads join the same pair of cities.

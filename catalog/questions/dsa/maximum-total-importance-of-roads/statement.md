A country has `n` cities, numbered from 0 to `n - 1`, and some two-way roads. Road `roads[i] = [a, b]` joins cities `a` and `b`.

Give each city a value from 1 to `n`, using every value exactly once. The importance of a road is the sum of the values of its two cities. The total importance is the sum over all roads.

Return the largest total importance you can reach. A city may have no roads, but it still takes one of the values.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 5 * 10^4`
- `1 <= roads.length <= 5 * 10^4`
- `roads[i].length == 2`
- `0 <= roads[i][0], roads[i][1] <= n - 1`
- `roads[i][0] != roads[i][1]`
- No two roads join the same pair of cities.

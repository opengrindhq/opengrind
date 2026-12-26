A country has `n` cities, numbered from 0 to `n - 1`, and some two-way roads between them. Road `roads[i] = [a, b]` joins cities `a` and `b`.

The rank of a pair of different cities is the number of roads that touch at least one of the two cities. A road that touches both cities counts once.

Return the largest rank over all pairs of different cities. The two cities need not be joined by a road.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100`
- `0 <= roads.length <= n * (n - 1) / 2`
- `roads[i].length == 2`
- `0 <= roads[i][0], roads[i][1] <= n - 1`
- `roads[i][0] != roads[i][1]`
- No two cities are joined by more than one road.

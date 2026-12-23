A company flies 2n candidates to interviews in two cities, A and B. Flying candidate `i` to city A costs `costs[i][0]`. Flying them to city B costs `costs[i][1]`.

<figure data-figure="question"></figure>

Each candidate flies to one city, and each city must get exactly n candidates.

Return the lowest total cost.

## Constraints

- `2 <= costs.length <= 100`
- `costs.length` is even, and n is half of it.
- `1 <= costs[i][0], costs[i][1] <= 1000`
- Fares may repeat, and a candidate's two fares may be equal.

A grid has `m` rows and `n` columns of cells. You place `k` identical pieces on `k` different cells. Each choice of `k` cells is one placement.

The Manhattan distance between cells `(r1, c1)` and `(r2, c2)` is `|r1 - r2| + |c1 - c2|`: the rows between them plus the columns between them.

For one placement, add the Manhattan distances of all its pairs of pieces, each pair once.

<figure data-figure="question"></figure>

Return the sum of these amounts over all placements. It can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= m, n <= 10^5`
- `2 <= m * n <= 10^5`
- `2 <= k <= m * n`

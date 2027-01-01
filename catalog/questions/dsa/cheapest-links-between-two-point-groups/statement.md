There are two groups of points. The first group has `size1` points and the second group has `size2` points, with `size1` at least `size2`.

You get a grid `cost`, where `cost[i][j]` is the price of linking point `i` of the first group to point `j` of the second group. A point can have as many links as it needs, and each link costs its own price.

Link the two groups so that every point in the first group has at least one link to the second group, and every point in the second group has at least one link to the first group.

Return the least total price of such links.

<figure data-figure="question"></figure>

## Constraints

- `1 <= size2 <= size1 <= 12`
- `cost` has `size1` rows, and each row has `size2` values
- `0 <= cost[i][j] <= 100`

Stones lie on the points of a grid, at most one on each point. You are given `stones`, where `stones[i] = [x_i, y_i]` says that stone `i` is in row `x_i` and column `y_i`.

You remove stones one at a time, in any order you like. A stone can be removed only if, at that moment, at least one other stone is still in its row or its column.

<figure data-figure="question"></figure>

Return the largest number of stones that can be removed. The picture shows the fourth example.

## Constraints

- `1 <= stones.length <= 1000`
- `0 <= x_i, y_i <= 10^4`
- No two stones share the same point.

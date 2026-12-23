Balloons are painted on a wall. Each one is a pair of integers `[start, end]` in the list `points`. It covers every point from `start` to `end`, and both ends count.

You shoot an arrow straight up from one point of the wall. It bursts every balloon that covers that point.

<figure data-figure="question"></figure>

Return the fewest arrows that burst every balloon.

The list can be in any order. The same balloon can appear more than once, and one arrow can burst all its copies.

## Constraints

- `1 <= points.length <= 10^5`
- `points[i].length == 2`
- `-2^31 <= start < end <= 2^31 - 1`

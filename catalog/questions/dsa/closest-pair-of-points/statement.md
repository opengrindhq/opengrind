Given a list of points in the plane, each written as an `[x, y]` pair, find how close together the closest two entries are.

<figure data-figure="question"></figure>

The squared distance between `(x1, y1)` and `(x2, y2)` is `(x1 - x2)^2 + (y1 - y2)^2`. Do not take a square root: return the squared value.

Two entries of the list count as different points even when they hold the same coordinates. Two copies of one point are at distance 0.

Return the smallest squared distance between any two different entries of the list.

## Constraints

- `2 <= points.length <= 10^5`
- Each point holds exactly two integers, `x` and `y`.
- `-10^5 <= x <= 10^5` and `-10^5 <= y <= 10^5`
- Checking every pair is too slow at the largest size; aim for `O(n log n)` time.

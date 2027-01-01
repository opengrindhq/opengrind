You are given points on a flat plane. `points[i]` is `[x, y]`, the position of one point.

A horizontal trapezoid uses four different points. Two of them share one y-coordinate, and the other two share a different y-coordinate.

<figure data-figure="question"></figure>

Count the sets of four points that make a horizontal trapezoid. The order of the points doesn't matter, so each set counts once. If there is no such set, the count is 0.

The count can be very large, so return it modulo 1,000,000,007: the remainder after dividing by that number.

## Constraints

- `4 <= points.length <= 10^5`
- `points[i].length == 2`
- `-10^8 <= points[i][0], points[i][1] <= 10^8`
- All points are different.

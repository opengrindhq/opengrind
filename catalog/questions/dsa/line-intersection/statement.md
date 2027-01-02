Two lines lie on a flat plane. Line AB passes through the points A and B. Line PQ passes through the points P and Q. Both lines run forever in both directions, past the points that name them.

Return the point where the two lines meet, as `[x, y]`. If they never meet, return `[-1, -1]`.

<figure data-figure="question"></figure>

The coordinates of the answer can be fractions. Two lines may also really meet at (-1, -1). Return that point in the same way.

## Constraints

- Each point is given as `[x, y]` with integer coordinates.
- `-10^4 <= x <= 10^4` and `-10^4 <= y <= 10^4` for every given point.
- A and B are different points, and P and Q are different points.
- The two lines are different, so they meet in at most one point.
- Each coordinate is accepted if it is within `10^-6` of the true value, or within a relative error of `10^-6` when the true value is larger than 1 in size.

Two lines lie on a flat 2D plane. Line AB passes through the points A and B. Line PQ passes through the points P and Q. Both lines run forever in both directions; they are not line segments.

Find the point where the two lines meet. The two lines are different, so they meet in at most one point.

Return the meeting point as [x, y]. Return `[-1, -1]` when the lines do not meet, for example when they are parallel. If the lines really do meet at (-1, -1), that point is returned in the same way. The tests check only the returned numbers.

## Constraints

- Each point is given as [x, y] with integer coordinates.
- `-10^4 <= x <= 10^4` and `-10^4 <= y <= 10^4` for every point.
- A and B are different points, and P and Q are different points.
- The two lines are different.
- Each coordinate is accepted if it is within `10^-6` of the true value, or within a relative error of `10^-6` when the true value is larger than 1 in magnitude.

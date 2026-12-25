You are given a list of points on a flat plane. Point `i` has its x at `points[i][0]` and its y at `points[i][1]`.

Decide whether there is a vertical line such that flipping every point across it gives back the same set of points. A flip moves a point the same distance to the other side of the line and keeps its y. A point on the line stays where it is.

<figure data-figure="question"></figure>

The line's x doesn't have to be an integer. The list may repeat a point, and copies count as one point.

Return `true` if such a line exists, and `false` otherwise.

## Constraints

- `1 <= points.length <= 10^4`
- `points[i].length == 2`
- `-10^8 <= points[i][0] <= 10^8`
- `-10^8 <= points[i][1] <= 10^8`

You get a list of points on a flat plane, `coordinates`, where each point is two integers, `[x, y]`. Decide whether every point lies on one straight line.

Return `true` if all the points lie on the same straight line, and `false` otherwise. The line can run in any direction, also straight up. Two points alone always lie on a line. The points come in any order.

The picture below shows the second example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= coordinates.length <= 1000`
- `coordinates[i].length == 2`
- `-10^4 <= coordinates[i][0], coordinates[i][1] <= 10^4`
- No two points in `coordinates` are the same.

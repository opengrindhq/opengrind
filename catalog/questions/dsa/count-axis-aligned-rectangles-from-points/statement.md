You are given `points`, a list of distinct points on a plane. Each point is a pair of integers `[x, y]`.

Count the rectangles whose four corners are all in the list. The sides must be parallel to the x and y axes, and a square counts. Rectangles may overlap or share corners, and other points may lie inside one or on its sides.

<figure data-figure="question"></figure>

Return the number of such rectangles, or `0` if there are none.

## Constraints

- `1 <= points.length <= 1000`
- `points[i].length == 2`
- `0 <= points[i][0], points[i][1] <= 10^4`
- All points are distinct.

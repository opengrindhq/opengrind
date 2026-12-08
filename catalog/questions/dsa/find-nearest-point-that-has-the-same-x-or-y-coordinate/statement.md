You are standing at coordinate `(x, y)` on a 2D plane and given a list of coordinates `points`, where each `points[i] = [px, py]`.

A point is considered valid if it lies on the same vertical or horizontal line as your location—that is, if `px == x` or `py == y`.

Among all valid points, find the one with the smallest Manhattan distance to `(x, y)`. The Manhattan distance between `(x1, y1)` and `(x2, y2)` is `|x1 - x2| + |y1 - y2|`. If multiple valid points tie for the minimum distance, return the one with the smallest index `i`. If no valid points exist, return `-1`.

## Constraints

- `1 <= points.length <= 10^4`
- `points[i].length == 2`
- `1 <= x, y, points[i][0], points[i][1] <= 10^4`

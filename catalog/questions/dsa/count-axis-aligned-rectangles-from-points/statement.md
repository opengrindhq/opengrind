You are given a list of distinct points on a flat plane. Point `i` is `points[i] = [x, y]`.

Count the rectangles whose four corners are all in the list. A rectangle here has sides parallel to the axes, so its corners are `(x1, y1)`, `(x1, y2)`, `(x2, y1)` and `(x2, y2)` for some `x1 < x2` and `y1 < y2`.

Return the number of such rectangles.

## Constraints

- `1 <= points.length <= 1000`
- `points[i].length == 2`
- `0 <= points[i][0], points[i][1] <= 10^4`
- All points are distinct.

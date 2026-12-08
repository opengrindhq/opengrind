You are given `n` distinct points on a plane. Point `i` sits at (`x_coord[i]`, `y_coord[i]`).

Choose four of these points that are the corners of a rectangle whose sides are parallel to the axes. The rectangle must have a positive width and a positive height. No other point may lie inside the rectangle or on its edges. The four corners are of course allowed.

Return the largest area of such a rectangle, or `-1` if no such rectangle exists.

## Constraints

- `1 <= n == x_coord.length == y_coord.length <= 2 * 10^5`
- `0 <= x_coord[i], y_coord[i] <= 8 * 10^7`
- All the points are distinct.

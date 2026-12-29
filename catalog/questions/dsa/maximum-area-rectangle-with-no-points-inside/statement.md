You are given `n` distinct points on a plane. Point `i` is at (`x_coord[i]`, `y_coord[i]`).

Choose four of the points that are the corners of a rectangle. Its sides must be parallel to the axes, and its width and height must be positive. No other point may lie inside it or on its edges.

Return the largest area of such a rectangle, or `-1` if there is none.

The picture shows the points of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n == x_coord.length == y_coord.length <= 2 * 10^5`
- `0 <= x_coord[i], y_coord[i] <= 8 * 10^7`
- All the points are distinct.

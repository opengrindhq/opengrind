You are given `points`, a list of distinct points on an infinite plane. `points[i]` is `[x, y]`.

Find the largest area of a rectangle that meets all of these rules:

- Its four corners are four of the given points.
- Its sides run parallel to the axes, and its width and height are both above zero.
- No other given point lies inside it or on its border.

Return that largest area, or `-1` if no rectangle meets the rules.

## Constraints

- `1 <= points.length <= 10`
- `points[i].length == 2`
- `0 <= points[i][0] <= 100` and `0 <= points[i][1] <= 100`
- All points are distinct.

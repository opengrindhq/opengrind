You are given `n` distinct points on a flat plane. Point `i` is `points[i] = [x, y]`.

Choose two different points, `A` and `B`. The pair is a candidate when `A` is upper left of `B`, meaning `A` is at least as far left as `B` and at least as high as `B` (larger `y` is higher). Two points give at most one such ordered pair, and each pair is counted once. The two points are then opposite corners of a rectangle. If they share an `x` or a `y` value, that rectangle is a flat segment.

A candidate counts only when no third point lies in its rectangle, the border included. A point on the border, or on the segment joining `A` and `B`, spoils the pair.

Return the number of pairs that count.

## Constraints

- `2 <= n <= 50`
- `points[i].length == 2`
- `0 <= points[i][0], points[i][1] <= 50`
- Every point in `points` is distinct.

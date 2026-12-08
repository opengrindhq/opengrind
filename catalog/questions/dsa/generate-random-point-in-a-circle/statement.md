Build a picker for a circle. You are given its radius and the coordinates of its centre. Each call to `rand_point` returns a point `[x, y]` inside the circle. The rim counts as inside.

Over many calls, every region of the circle should be equally likely to be hit, relative to its share of the circle's area. Rounding in the returned coordinates is fine.

Implement the `Solution` class:

- `Solution(radius, x_center, y_center)` sets up the circle.
- `rand_point()` returns one point `[x, y]` inside the circle.

## Constraints

- `0 < radius <= 10^8`
- `-10^7 <= x_center, y_center <= 10^7`
- At most `3 * 10^4` calls will be made to `rand_point`.

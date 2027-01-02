You stand at the point `(1, 1)` on a plane of integer points that has no edges. From a point `(x, y)`, one move takes you to one of these four:

- `(x, y - x)`
- `(x - y, y)`
- `(2 * x, y)`
- `(x, 2 * y)`

<figure data-figure="question"></figure>

A route may pass through points with zero or negative coordinates.

Given a target point `(target_x, target_y)`, return `true` if some number of moves takes you from `(1, 1)` to the target, and `false` otherwise. Making no moves is allowed, so the target `(1, 1)` gives `true`.

## Constraints

- `1 <= target_x <= 10^9`
- `1 <= target_y <= 10^9`

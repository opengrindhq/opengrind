A rectangle has its bottom-left corner at `(0, 0)` and its top-right corner at `(xCorner, yCorner)`.

You are also given `circles`, where `circles[i] = [x, y, r]` is a circle centred at `(x, y)` with radius `r`. A circle may lie partly or fully outside the rectangle. Circles may overlap or repeat.

<figure data-figure="question"></figure>

Can a route run from `(0, 0)` to `(xCorner, yCorner)` so that:

- every point of the route lies inside the rectangle,
- the route never touches a circle or goes inside one, and
- the route meets the rectangle's edges only at those two corners?

The route may bend in any way. Return `true` if such a route exists, and `false` if it does not.

## Constraints

- `3 <= xCorner, yCorner <= 10^9`
- `1 <= circles.length <= 1000`
- `circles[i].length == 3`
- `1 <= x, y, r <= 10^9` for every circle `[x, y, r]`

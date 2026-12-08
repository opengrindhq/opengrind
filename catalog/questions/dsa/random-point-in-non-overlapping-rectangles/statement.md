You are given a list of rectangles that do not overlap. Each rectangle is written `[a, b, x, y]`: `(a, b)` is its bottom-left corner and `(x, y)` is its top-right corner. Both corners belong to the rectangle, so every integer point on its edges counts as covered.

Build a picker over these rectangles. Each call to `pick` returns one integer point `[u, v]` that is covered by one of the rectangles. Every covered integer point must be equally likely to be returned, and each call is independent of the others.

Implement the class `Solution`:

- `Solution(rects)` stores the given rectangles.
- `pick()` returns an integer point `[u, v]` covered by one of the rectangles. Every covered integer point has the same chance of being returned.

## Constraints

- `1 <= rects.length <= 100`
- `rects[i].length == 4`
- `-10^9 <= a < x <= 10^9`
- `-10^9 <= b < y <= 10^9`
- `x - a <= 2000`
- `y - b <= 2000`
- The rectangles do not overlap.
- At most `10^4` calls are made to `pick`.

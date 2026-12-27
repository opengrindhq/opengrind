A truck starts at a head office and must visit every building once, then come back.

Point 0 is the head office, at `(0, 0)`. Every other point is a building, and point `i` stands at `(xs[i], ys[i])`. `adjacent[i][j]` is 1 when a road joins points `i` and `j`, and 0 when none does. Roads run both ways.

Find a route that starts at the head, follows roads, visits every building exactly once and returns to the head. With one building, the same road serves both ways. Return it as a list of `[x, y]` coordinates in the order visited, so `[0, 0]` is both first and last. If several routes work, return any of them. If none does, return `[[-1]]`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= xs.length <= 12`
- `ys` has the same length as `xs`, and `adjacent` is a square grid of that size.
- `xs[0] = 0` and `ys[0] = 0`.
- `-1000 <= xs[i], ys[i] <= 1000`
- All points are different.
- `adjacent[i][j]` is 0 or 1, `adjacent[i][j] = adjacent[j][i]`, and `adjacent[i][i] = 0`.

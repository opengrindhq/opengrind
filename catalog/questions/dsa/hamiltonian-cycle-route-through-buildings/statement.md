A head office stands at (0,0). There are some office buildings, and a truck must visit each one exactly once.

Point 0 of `xs` and `ys` is always the head, at (0,0). Every other point is a building. `adjacent[i][j]` is 1 when a road joins point i and point j, and 0 when none does. Roads run both ways, and no point is joined to itself.

Start at the head, drive along roads, visit every building exactly once, and return to the head. Return the route as a list of [x, y] coordinates. The first and last entries are both [0, 0]. Any valid route is accepted.

If no such route exists, return [[-1]].

## Constraints

- `2 <= xs.length <= 12`
- `ys` has the same length as `xs`, and `adjacent` is that length by that length.
- `xs[0] = 0` and `ys[0] = 0`.
- `-1000 <= xs[i] <= 1000` and `-1000 <= ys[i] <= 1000`.
- All points are different.
- `adjacent[i][j]` is 0 or 1, `adjacent[i][j] = adjacent[j][i]`, and `adjacent[i][i] = 0`.

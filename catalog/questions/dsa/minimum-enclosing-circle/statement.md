You have N locations on a flat map, each given by an x value and a y value. Draw the disc of smallest size whose edge or interior covers every location.

Return a list of three numbers `[cx, cy, r]`: the x value of the disc's middle, the y value of the middle, and the disc's radius. Answers within a relative tolerance of `10^-5` count as correct. The tests check that every location lies inside your disc (within that tolerance) and that the radius matches the smallest possible one.

Location `i` sits at (`xs[i]`, `ys[i]`).

## Constraints

- `1 <= xs.length <= 100000`
- `ys.length` equals `xs.length`
- `-10000 <= xs[i] <= 10000` and `-10000 <= ys[i] <= 10000`

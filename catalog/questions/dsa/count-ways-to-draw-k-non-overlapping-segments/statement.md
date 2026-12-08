Points sit at whole-number positions `0` to `n - 1` on a line. A segment joins two of these points and must cover at least two points, so its two endpoints are different positions.

Draw exactly `k` segments. Two segments may touch at a shared endpoint, but they may not overlap along any stretch of the line. The segments do not have to cover every point.

Return how many different sets of `k` segments can be drawn this way. The count can be huge, so return it modulo `10^9 + 7`.

## Constraints

- `2 <= n <= 1000`
- `1 <= k <= n - 1`

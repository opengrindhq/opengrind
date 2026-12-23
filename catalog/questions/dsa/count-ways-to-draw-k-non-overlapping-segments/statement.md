There are `n` points on a line, at positions `0` to `n - 1`. A segment joins two different points.

Draw exactly `k` segments. Two segments may touch at a shared endpoint, but they may not overlap along any stretch of the line. Some points may be left uncovered.

<figure data-figure="question"></figure>

Return the number of different sets of `k` segments that can be drawn. The order of the segments does not matter. The count can be huge, so return it modulo `10^9 + 7`.

## Constraints

- `2 <= n <= 1000`
- `1 <= k <= n - 1`

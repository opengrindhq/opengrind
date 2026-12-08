Point `i` sits at (`xs[i]`, `ys[i]`). There are `n` points.

Split the points into two groups. Each point goes into exactly one group, and each group must hold at least one point.

The Manhattan distance between two points is the gap in x plus the gap in y, both taken as positive numbers.

The partition factor of a split is the smallest Manhattan distance between two points that share a group. If no group holds two points, the factor is 0.

Return the largest partition factor over all splits. When there are only two points, each one must be in its own group, so the answer is 0.

## Constraints

- `2 <= n <= 300`, where `n` is the length of `xs` and `ys`, which are equal
- `-10^4 <= xs[i], ys[i] <= 10^4`

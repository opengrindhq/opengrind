You are given `n` points. Point `i` sits at (`xs[i]`, `ys[i]`), and two points can be at the same place.

Split the points into two groups. Each point goes into exactly one group, and each group must hold at least one point.

The Manhattan distance between two points is the gap between their x values plus the gap between their y values. Neither gap is ever negative.

A split scores the smallest Manhattan distance between any two points that share a group. This score is called the partition factor. If no two points share a group, it is 0.

Return the largest partition factor of any split.

The picture shows the points of the first example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 300`, where `n` is the length of both `xs` and `ys`
- `-10^4 <= xs[i], ys[i] <= 10^4`, all integers

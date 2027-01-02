A flat plane starts with no obstacles. You are given a list `queries` and an integer `k`.

Each query `queries[i] = [x, y]` places one obstacle at the point `(x, y)`. Obstacles are never removed, and no two are placed at the same point.

The distance of an obstacle from the origin `(0, 0)` is `|x| + |y|`. After each query, report the distance of the k-th nearest obstacle placed so far, where the nearest counts as the first. Obstacles at the same distance take one place each.

Return an array `results`, where `results[i]` is that distance after query `i`. While there are fewer than `k` obstacles, `results[i]` is `-1`.

The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= queries.length <= 2 * 10^5`
- `queries[i]` holds two integers.
- All `queries[i]` are unique.
- `-10^9 <= queries[i][0], queries[i][1] <= 10^9`
- `1 <= k <= 10^5`

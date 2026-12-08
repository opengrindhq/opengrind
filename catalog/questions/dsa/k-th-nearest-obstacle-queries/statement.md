Picture an endless flat plane with no obstacles at first. You are given a list `queries` and an integer `k`.

Each query `queries[i] = [x, y]` places an obstacle at the point with coordinates `x` and `y`. No obstacle is already at that point when the query is made.

The distance of an obstacle from the origin `(0, 0)` is `|x| + |y|`. After each query, report how far the k-th closest obstacle lies, counting the closest one as first. Two obstacles at the same distance count as two separate obstacles.

Return an array `results`, where `results[i]` is that distance after query `i`. If there are fewer than `k` obstacles at that moment, `results[i]` is `-1`.

## Constraints

- `1 <= queries.length <= 2 * 10^5`
- `queries[i]` holds two integers.
- All `queries[i]` are unique.
- `-10^9 <= queries[i][0], queries[i][1] <= 10^9`
- `1 <= k <= 10^5`

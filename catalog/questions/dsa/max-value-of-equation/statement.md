You are given points on a plane, each written as `[x, y]`. The points are listed in order of increasing `x`, and no two points share an `x` value.

For two different points `i` and `j`, with `i` listed first, the value of the pair is `y_i + y_j + |x_i - x_j|`. A pair counts only when the distance between their `x` values is at most `k`.

Return the largest value of any pair that counts. At least one pair is guaranteed to be within distance `k`.

## Constraints

- `2 <= points.length <= 10^5`
- Each `points[i]` has exactly two values, `x` and `y`.
- `-10^8 <= x, y <= 10^8`
- `0 <= k <= 2 * 10^8`
- The `x` values are strictly increasing from the first point to the last.
- At least one pair of points has an `x` distance of at most `k`.

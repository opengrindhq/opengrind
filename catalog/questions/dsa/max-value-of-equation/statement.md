You are given a list of points, each written as `[x, y]`, and an integer `k`. The points are in order of increasing `x`, and no two share an `x` value.

Pick two different points, `i` and `j`. The pair counts only when `|x_i - x_j|` is at most `k`. Its value is:

`y_i + y_j + |x_i - x_j|`

Return the largest value of any pair that counts. At least one pair always counts. The answer can be negative.

The picture shows the points of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= points.length <= 10^5`
- `points[i].length == 2`
- `-10^8 <= x, y <= 10^8`
- `0 <= k <= 2 * 10^8`
- The `x` values are strictly increasing.
- At least one pair of points has an `x` distance of at most `k`.

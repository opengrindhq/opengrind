You are given `n` distinct points on a flat plane. Point `i` is `points[i] = [x, y]`.

Pick a middle point `i` and two other points `j` and `k`, with `j` different from `k`. Those three points form a boomerang when `j` and `k` are the same straight-line distance from `i`. The order matters: `(i, j, k)` and `(i, k, j)` count as two different boomerangs.

Return the number of boomerangs.

## Constraints

- `1 <= n <= 500`
- `points[i].length == 2`
- `-10^4 <= x, y <= 10^4`
- All points are distinct.

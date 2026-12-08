You are given `n` points on a plane, listed in `coordinates`, where `coordinates[i] = [x, y]` is point number `i`, counting from 0. All points are different.

A path is a list of points taken from `coordinates`, in some order. A path is increasing when each point in it has a larger `x` and a larger `y` than the point just before it. A single point is also a path.

You are also given an index `k`. Return the most points an increasing path can have if that path passes through point `k`.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `coordinates`
- `coordinates[i].length == 2`
- `0 <= coordinates[i][0], coordinates[i][1] <= 10^9`
- All points are different.
- `0 <= k < n`

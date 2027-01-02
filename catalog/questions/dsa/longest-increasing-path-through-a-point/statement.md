You are given a list of points on a plane. Point `i` is `coordinates[i] = [x, y]`, and points are numbered from 0. All points are different, but two of them may share an `x` or a `y`.

A path visits some of the points, in any order you choose. A path is increasing when each point has a strictly larger `x` and a strictly larger `y` than the point before it. A single point is also an increasing path.

You are also given an index `k`. Return the largest number of points in an increasing path that visits point `k`.

The picture below draws the points of the first example. Point `k` is purple.

<figure data-figure="question"></figure>

## Constraints

- `1 <= coordinates.length <= 10^5`
- `coordinates[i].length == 2`
- `0 <= x, y <= 10^9`
- All points are different.
- `0 <= k < coordinates.length`

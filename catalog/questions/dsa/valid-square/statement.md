You are given four points on a flat plane, `p1`, `p2`, `p3` and `p4`. Each is a list `[x, y]` of two integers. The points come in no particular order, and some of them may be the same point.

Return `true` if the four points are the corners of a square, and `false` otherwise.

A square has four sides of the same length, above zero, and four right angles. It may be tilted: its sides don't have to run along the axes.

<figure data-figure="question"></figure>

## Constraints

- `p1.length == p2.length == p3.length == p4.length == 2`
- `-10^4 <= x, y <= 10^4` for every point.

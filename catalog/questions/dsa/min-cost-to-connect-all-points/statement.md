You are given `points`, a list of points on a flat plane, where `points[i] = [x_i, y_i]`. All points are distinct.

Joining two points costs their Manhattan distance: `|x_i - x_j| + |y_i - y_j|`, the gap across plus the gap up.

Return the smallest total cost of joins that connects all the points. Two points are connected if you can get from one to the other along joins, directly or through other points. The joins must not form a loop, so exactly one path links any two points.

<figure data-figure="question"></figure>

A single point needs no joins, so its answer is 0.

## Constraints

- `1 <= points.length <= 1000`
- `-10^6 <= x_i, y_i <= 10^6`
- All coordinates are integers.

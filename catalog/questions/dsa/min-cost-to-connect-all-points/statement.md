Some points lie on a flat plane at integer coordinates. You are given `points`, where `points[i] = [x_i, y_i]` is the position of the i-th point. All points are distinct. One point needs no joins, so its cost is 0.

Joining two points costs their Manhattan distance, which is `|x_i - x_j| + |y_i - y_j|`.

Find the smallest total cost of joins that connects every point to every other point, directly or through other points. The joins must not form a loop, so exactly one path links any two points.

## Constraints

- `1 <= points.length <= 1000`
- `-10^6 <= x_i, y_i <= 10^6`
- All points are distinct.

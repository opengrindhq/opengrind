You are given `n` points on a flat grid in the array `points`, where `points[i] = [x, y]`. You start at the first point at time 0, and must visit the rest in the order they are listed.

Each second, you can take one step in any of eight directions: up, down, left, right, or along one of the four diagonals. A diagonal step moves one unit in x and one unit in y.

You may pass over a point that comes later in the list, but that does not count as visiting it. If a point repeats the one before it, visiting it takes no time.

The picture shows the points of the third example, named A to D in the order to visit them.

<figure data-figure="question"></figure>

Return the fewest seconds needed to visit all the points in order.

## Constraints

- `1 <= points.length <= 100`
- `points[i].length == 2`
- `-1000 <= points[i][0], points[i][1] <= 1000`

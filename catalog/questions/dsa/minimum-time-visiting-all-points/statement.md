You are given `n` points on a flat grid, listed in the array `points`, where `points[i] = [x, y]`. You start at the first point at time 0, and then visit the rest in the order they are listed. A point that repeats the one before it costs no time.

In one second you can take one step in any of eight directions: up, down, left, right, or diagonally. While you walk, you may pass over points that come later in the list. Passing over a point does not count as visiting it.

Return the fewest seconds needed to visit all the points in order.

## Constraints

- `1 <= points.length <= 100`
- `points[i].length == 2`
- `-1000 <= points[i][0], points[i][1] <= 1000`

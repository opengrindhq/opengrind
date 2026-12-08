You are given a collection of points on a two-dimensional grid, where each point has an x-coordinate and a y-coordinate.

A vertical area is formed between two vertical boundaries at horizontal positions `x1` and `x2` with `x1 < x2`, where each boundary is the x-coordinate of some point in the collection. The area spans indefinitely along the vertical direction. Points located directly on either boundary line are not considered inside the area.

Find the maximum width `x2 - x1` of such an area that contains no points strictly inside it. Several points may share an x-coordinate. If every point has the same x-coordinate, no area exists and the answer is 0.

## Constraints

- `2 <= points.length <= 10^5`
- `points[i].length == 2`
- `0 <= points[i][0], points[i][1] <= 10^9`

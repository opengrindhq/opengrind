You are given a list of `points` on a plane. Each point is `[x, y]`.

A vertical strip lies between two vertical lines, and each line goes through at least one of the points. The strip runs up and down forever. Its width is the distance between the two lines.

Return the width of the widest strip with no point strictly inside it. A point on one of the two lines is not inside.

<figure data-figure="question"></figure>

The points come in any order, and several may share an x-coordinate. If all of them do, return 0.

## Constraints

- `2 <= points.length <= 10^5`
- `points[i].length == 2`
- `0 <= points[i][0], points[i][1] <= 10^9`

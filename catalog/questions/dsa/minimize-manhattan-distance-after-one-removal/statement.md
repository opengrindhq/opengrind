You are given a list of points on a plane, where `points[i] = [x, y]`. The distance between two points is their Manhattan distance: the gap between their x values plus the gap between their y values.

<figure data-figure="question"></figure>

Remove exactly one entry from the list. Among the points that remain, find the largest distance between any two of them.

Choose the point to remove so that this largest distance is as small as possible. Return that distance.

Two entries may hold the same point. Removing one of them leaves the other in place.

## Constraints

- `3 <= points.length <= 10^5`
- `points[i].length == 2`
- `1 <= points[i][0], points[i][1] <= 10^8`
- All coordinates are integers.

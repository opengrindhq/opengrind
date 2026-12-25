You are standing at `(x, y)` on a flat plane. You are given a list `points`, where `points[i] = [px, py]` is the location of one point.

A point is **valid** if it shares your x or your y: `px == x` or `py == y`. In other words, it is on the vertical or the horizontal line through you. A point exactly where you stand is valid too.

<figure data-figure="question"></figure>

Return the index of the valid point closest to you, counting indexes from 0.

- Closest means the smallest Manhattan distance. Between `(x1, y1)` and `(x2, y2)` that is `|x1 - x2| + |y1 - y2|`.
- If several valid points tie for closest, return the smallest index among them.
- If no point is valid, return `-1`.
- The same location may appear in the list more than once.

## Constraints

- `1 <= points.length <= 10^4`
- `points[i].length == 2`
- `1 <= x, y, points[i][0], points[i][1] <= 10^4`

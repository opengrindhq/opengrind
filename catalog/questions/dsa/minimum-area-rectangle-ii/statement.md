Each point is a pair `[x, y]`, and the list `points` holds distinct points. Four of these points can be the corners of a rectangle with a positive area. A square counts. The sides of that rectangle may be tilted at any angle; they need not run parallel to the axes.

Find the smallest area of any such rectangle. If the points give no rectangle, the answer is `0`. A result within `0.00001` of the true area is accepted.

## Constraints

- `points` has at least 1 and at most 50 entries, each holding exactly 2 integers.
- Each coordinate is at least 0 and at most 40000.
- No two points are the same.

Points arrive one at a time on a flat grid with a horizontal x-axis and a vertical y-axis. Build a class that does two things:

- It stores each new point it is given. A point that is given more than once is stored once per copy, and each copy counts as a different point.
- For a query point, it counts the squares that the query point can form with three stored points. A square here has four sides of equal length, each parallel to the x-axis or the y-axis, and it must have positive area. The query point is one corner of the square, and the other three corners must be three stored points, each taken as a separate point. Two copies of the same point count as two different points.

Implement the class `DetectSquares`:

- `DetectSquares()` creates an empty structure.
- `add(point)` stores the point `point = [x, y]`.
- `count(point)` returns the number of squares that the query `point = [x, y]` forms, as described above.

## Constraints

- `point.length == 2`
- `0 <= x, y <= 1000`
- At most 3000 calls in total are made to `add` and `count`.

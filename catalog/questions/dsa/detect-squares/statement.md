Points arrive one at a time on a flat plane. Build a class that stores them and counts squares.

Implement the class `DetectSquares`:

- `DetectSquares()` starts with no points stored.
- `add(point)` stores the point `[x, y]`. The same point may be added more than once, and each copy counts as a separate point.
- `count(point)` takes a query point `[x, y]`. It returns how many ways there are to pick three stored points that make a square with it, the query being the fourth corner.

The square's sides must be parallel to the x-axis and the y-axis, and its area must be above zero. The query point may or may not be stored, and a query stores nothing. If there is no such square, return `0`.

The picture below shows the points of the fourth example and its query.

<figure data-figure="question"></figure>

## Constraints

- `point.length == 2`
- `x` and `y` are integers, and `0 <= x, y <= 1000`
- At most 3000 calls in total are made to `add` and `count`.

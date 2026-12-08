## Compare the two directions from the first point

Three points are a boomerang unless two of them coincide or all three lie on one line. A single test covers both cases.

Take the first point as the base. The second point sits at a step of `(x2 - x1, y2 - y1)` from it, and the third at `(x3 - x1, y3 - y1)`. The three points lie on one line exactly when those two steps point the same way, which is when their cross products match:

`(x2 - x1) × (y3 - y1) = (y2 - y1) × (x3 - x1)`

Writing it this way means no division happens. A vertical line has a step with a zero x part, and a slope would divide by zero, but the products still compare fine. If two points coincide, one step is zero, both sides become zero, and the test again reports a line. So the answer is true exactly when the two sides differ.

On `[[0, 0], [1, 2], [2, 1]]`, the left side is `(1 - 0) × (1 - 0) = 1`, and the right side is `(2 - 0) × (2 - 0) = 4`. They differ, so the points form a boomerang.

This takes one comparison, so the time is O(1) and the space is O(1).

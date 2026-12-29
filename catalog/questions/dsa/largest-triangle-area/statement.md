You are given points on a flat plane. Point `i` is `points[i] = [x, y]`, and both coordinates are integers.

Pick any three different points. They make a triangle with some area. Three points on one straight line make a flat triangle, with area 0.

<figure data-figure="question"></figure>

Return the largest area of any triangle that can be made from three of the points. An answer within 0.00001 of the true value is accepted.

## Constraints

- `3 <= points.length <= 50`
- `-50 <= x, y <= 50` for every point
- All the points are different.

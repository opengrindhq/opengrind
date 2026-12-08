## Try every four points

Any four points can be checked. They form a rectangle with sides parallel to the axes exactly when their x values come in two pairs and their y values come in two pairs. If so, the width and height come from the smallest and largest values, and the area is recorded. Keep the smallest area seen.

This is correct, but there are about n⁴ / 24 groups of four. At 500 points that is billions of groups, far too many.

## Check the other two corners for each diagonal pair

Two corners that differ in both x and y can be opposite corners of a rectangle. Given those two, the other two corners are fixed: they sit at `(x1, y2)` and `(x2, y1)`. So for each such pair, look those two points up in a set of all the points. If both are there, the rectangle exists, and its area is `|x1 - x2| × |y1 - y2|`.

Pairs that share an x or a y value are skipped, since they can't be opposite corners. Each lookup takes constant time, so the whole run is O(n²) time and O(n) space. At 500 points that is about 125,000 pairs.

On the first example, `[[0, 0], [0, 5], [3, 0], [3, 5], [1, 2]]`:

| Opposite corners | Other two corners | Both present? | Area |
|---|---|---|---|
| (0, 0) and (3, 5) | (0, 5) and (3, 0) | yes | 15 |
| (0, 5) and (3, 0) | (0, 0) and (3, 5) | yes | 15 |
| (0, 0) and (1, 2) | (0, 2) and (1, 0) | no | none |

The smallest area is 15.

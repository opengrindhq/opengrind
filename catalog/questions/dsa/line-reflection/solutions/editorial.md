## Try every candidate line

If a vertical line reflects the set, it must send the first point to some point in the set. So the line's total `x + x'` (the sum of a point's x and its mirror's x) is the first point's x plus some other point's x. Try each of those totals. For each one, check that every point's mirror is in the set, using a set of the points.

The check stops at the first mirror that is missing. In the worst case every candidate passes most of the set before failing, so this is O(n^2) time and O(n) space.

## Fix the line from the outermost points

Any line that reflects the set must send the smallest x to the largest x. So the line sits at the midpoint of those two, and its total is the smallest x plus the largest x. Put every point in a set. Then a point at `(x, y)` has its mirror at `(total - x, y)`, and the set reflects onto itself exactly when every mirror is in the set.

Walk through the third example, `points = [[0, 3], [5, 3], [2, 3], [3, 3]]`:

- The smallest x is 0 and the largest is 5, so the total is 5.
- The mirror of `(0, 3)` is `(5, 3)`, which is in the set.
- The mirror of `(2, 3)` is `(3, 3)`, which is in the set.
- Every other mirror is also in the set, so the answer is true.

This takes O(n) time and O(n) space.

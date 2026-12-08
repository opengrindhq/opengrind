A list of test cases is given. Each case describes two circles. The first has its center at (x1, y1) and radius r1. The second has its center at (x2, y2) and radius r2.

For each case, decide whether the two circles intersect. Touching counts as intersecting. A circle lying wholly inside the other one, without touching it, does not count. Identical circles do intersect, and a radius of 0 is a single point that counts when it lies on or inside the other circle's outline.

Return one answer per case, in the same order: YES if the circles intersect or touch, NO otherwise.

The argument cases is a list of cases. Each case is a list of six integers in this order: x1, y1, x2, y2, r1, r2.

## Constraints

- `1 <= cases.length <= 10`
- Each case has exactly six integers.
- `-10^9 <= x1, y1, x2, y2 <= 10^9`
- `0 <= r1, r2 <= 10^9`

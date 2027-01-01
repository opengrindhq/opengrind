You are given a list of cases. Each case describes two circles by their centers and radii.

For each case, decide whether the outlines of the two circles share at least one point. Return `YES` if they do and `NO` if they don't, in the same order as the cases.

<figure data-figure="question"></figure>

- Circles that only touch count as `YES`.
- A circle wholly inside the other, without touching it, is `NO`.
- Two identical circles are `YES`.
- A circle of radius 0 is a single point. It is `YES` only when that point lies on the other circle's outline, or both circles are the same point.

Each case is a list of six integers in this order: `x1, y1, x2, y2, r1, r2`. The first circle has its center at `(x1, y1)` and radius `r1`. The second has its center at `(x2, y2)` and radius `r2`.

## Constraints

- `1 <= cases.length <= 10`
- Each case has exactly six integers.
- `-10^9 <= x1, y1, x2, y2 <= 10^9`
- `0 <= r1, r2 <= 10^9`

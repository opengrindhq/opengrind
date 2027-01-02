## Pattern

Find the one point that decides the answer, by clamping each coordinate into the rectangle's range. Then compare its distance with the radius.

## Key insight

The gap across depends only on x, and the gap up depends only on y. So the nearest point of the rectangle is the nearest x together with the nearest y.

## Questions that lead there

1. Show `question`. Where do these two shapes meet, and is that point a corner?
2. How do you tell if one point is inside the circle? Can you do it without a square root?
3. How would you answer with no cleverness at all? Show `every-point`, then step through it.
4. Look at the full grid of numbers. What happens along a row? Which row is smallest in every column?
5. If the circle misses the nearest point, can it reach any other?
6. Which x in the rectangle's range is closest to the centre's x? Does the answer change with y?
7. What if the centre's x is already inside the range? Show `nearest`, then step through it.
8. What changes when the centre is outside in both directions? Show `past-a-corner`, then step through it.
9. What do the two gaps come to when the centre is inside the rectangle?
10. Could you grow the rectangle by the radius and just ask if the centre is in it? Show `grown-box`, then step through it.

## Traps

- **Checking only the four corners.** Ask where else on a side the circle could touch. Let them run `example-4`.
- **Growing the rectangle by the radius.** Ask how far the grown box's corner is from the real corner. Let them run `diagonal-just-outside`.
- **Using `<` in place of `<=`.** Touching at one point counts. Let them run `exact-corner-touch`.
- **Adding the two gaps and comparing the sum with the radius.** The straight line is shorter than going across and then up. Let them run `exact-corner-touch`.
- **Always measuring to the nearer side.** When the centre is between the two sides, the gap is 0. Let them run `example-3`.

## Prerequisites

- Points on a plane, with x going right and y going up.
- The right-triangle rule: across × across + up × up gives the distance squared.

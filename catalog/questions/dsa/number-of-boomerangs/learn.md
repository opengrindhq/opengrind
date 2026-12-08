## Pattern

Fix one point as the middle, then count pairs of other points that match on one measurement.

## Key insight

The two outer points only matter through how far each one is from the middle. Group the points by that distance. A group of m points gives m times (m minus 1) ordered pairs.

## Questions that lead there

1. How many triples does checking every one take for 500 points?
2. For a fixed middle point, what must be true about its two outer points?
3. Could you measure every other point's distance from the middle once, instead of comparing pairs of points?
4. If five points are the same distance from the middle, how many ordered pairs can you pick from them?
5. Does the answer change if you swap the two outer points? What does the tuple say about order?
6. How would you keep a tally of how many points share each distance?

## Traps

- **Counting each pair once.** Ask: "Is `(i, j, k)` the same boomerang as `(i, k, j)`?" Let them run `one-center-trap`.
- **Measuring the walk.** Ask: "Does the problem measure the straight line or the walk along the grid?" Let them run `manhattan-trap`.

## Prerequisites

- Squared distances, and why they avoid square roots.
- Counting with a dictionary or map.

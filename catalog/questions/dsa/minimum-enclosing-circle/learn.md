## Pattern

Add the points one at a time in random order. Keep the best answer so far, and rebuild it only when a new point breaks it.

## Key insight

A point outside the smallest circle so far must be on the edge of the next one. Two or three edge points fix a circle, and after a shuffle a new point is rarely one of them.

## Questions that lead there

1. Show `question`. If I hand you a circle, how do you check that it holds every point?
2. Where would you put the centre? Is the average of the points a good guess? Show `average-centre`, then step through it.
3. Which points decide the smallest circle? How few of them can there be?
4. What would it cost to try every pair and every three points?
5. Say you have the smallest circle for some points, and one more arrives. What if it is inside?
6. What if it is outside? Could the new smallest circle hold it with room to spare? Show `must-touch` up to the red circle, ask, then show the green one.
7. Now D is fixed on the edge. How would you find the others? Step `rebuild` to the row where D is outside, then ask for each next circle before you show it.
8. Which points does the innermost loop need to look at, and why not the later ones?
9. Which points cost us a rebuild, and which cost one check? Show `skipped`, then step through it.
10. In which order would the points make every one of them cause a rebuild?
11. In a random order, how likely is it that the last point is one that fixes the circle? Put up the end of `skipped`, and ask what happens if C comes last, and what if D does.

## Traps

- **The average as the centre.** A crowd on one side pulls it away. Let them run `centroid-trap`.
- **The farthest pair as the whole answer.** A third point can still be outside that circle. Let them run `example-1`.
- **Always using three points.** In a wide triangle, two points at opposite ends give a smaller circle. Let them run `obtuse-trap`.
- **Stretching the old circle to reach the new point.** The result holds everything but is too large. Let them run `example-2` without the shuffle: some orders hide the mistake.
- **No shuffle.** The answers are right, but points in order along a line keep causing rebuilds, about a billion checks in all. Let them run `line-cloud` in Python, which runs out of time.
- **Comparing with no allowance for rounding.** A point on the edge can measure a hair outside. The tests don't catch this, so ask what rounding does to a distance that should equal the radius.

## Prerequisites

- The distance between two points, and the midpoint.
- Solving two linear equations, for the centre of the circle through three points.
- What an average cost over random choices means.

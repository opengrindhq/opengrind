## Test every grid point

One circle's points are easy to find. The hard part is that circles overlap, and a shared point must count once.

So go through the points, not the circles. Every centre is at least `r` from both axes, so no circle reaches below 0. None reaches past `top`, the largest `x + r` or `y + r`. Look at each point of that square grid, and stop at the first circle that holds it.

A point is inside a circle when its distance to the centre is at most `r`. Distances need square roots, so compare squares instead: `dx² + dy² <= r²`, where `dx` and `dy` are the gaps across and down. Both sides are whole numbers, so a point on the edge is never lost to rounding.

The picture below tests the nine points of the third example, where both circles are the same. Watch the green cells: each adds one to the count, although two circles hold it.

<figure data-figure="every-point"></figure>

This is correct, because each point is looked at once and counted at most once. With G grid points and n circles it takes O(G × n) time and O(1) space. At the limits that is 40,401 points and 200 circles, about 8 million tests. Most of them ask the same thing again: if a circle holds a point, it often holds the next one too.

## Sweep row by row with intervals

Look at one row of points. A circle covers points that stand side by side in it, with no gaps. So two ends describe everything the circle does to that row.

To find the ends, let `dy` be how many rows the centre is away. The test is still `dx² + dy² <= r²`. So `dx²` may use what is left, `r² - dy²`. The largest whole number whose square fits is `half`, and the run goes from `x - half` to `x + half`. When less than nothing is left, the circle misses the row.

Writing every point of every run would be slow again. Keep only the changes, in a row of boxes named `diff`: add 1 where a run starts, and take 1 away just past its end. This is a difference array.

The picture below does this for the fourth example, one circle on one row at a time. Watch row 2, where the green run of circle B falls partly on the blue one of circle A.

<figure data-figure="runs"></figure>

Now walk the row from left to right, adding up the boxes. The sum is the number of circles covering the point you are on. In row 2, `diff` is 1, 0, 0, 1, 0, -1, -1, so the sums are 1, 1, 1, 2, 2, 1. None of the six is 0, so the row adds six points, and the overlap needs no special care.

The picture below walks the third example. Every sum above 0 is a 2, because both circles cover the point. Each still adds only one.

<figure data-figure="count-row"></figure>

### Why it's correct

In one row, every point up to `half` columns from the centre passes the distance test, and every point farther out fails it. So the run holds exactly the circle's points. The sum is above 0 exactly when at least one run covers the column. Each point is visited once, in its own row, so it is counted at most once.

Adding up each circle's own count goes wrong on overlaps. On `[[5, 5, 2], [6, 5, 2]]` that gives 13 + 13 = 26, but the answer is 18.

A square root can also go wrong. Round it down, never to the nearest. With 3 left, `half` is 1, because 2² is 4 and doesn't fit. Code that takes a floating-point root should check the whole number it gets, and step it up or down if it is off.

### Cost

With R rows, W columns and n circles, each row costs n runs and one walk. That is O(R × (n + W)) time, about 80,000 steps at the limits instead of 8 million. The boxes of one row take O(W) space.

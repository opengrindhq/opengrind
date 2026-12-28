## Test every point against every circle

One circle and one point is an easy question. The work is asking it exactly, and asking it for every circle.

### One point, one circle

A point is in a circle when it is no farther from the center than the radius. We know two gaps: how far the point is across from the center, and how far up or down.

It is tempting to check that each gap is at most the radius. That accepts a square box, and a box has corners the circle leaves out. The picture below puts a point in such a corner, then measures the straight line to it.

<figure data-figure="one-point"></figure>

The gaps and the straight line make a right triangle. So line × line equals across × across + up × up. This is the Pythagorean theorem.

We could take a square root to get the length itself. We don't need to. Neither length is negative, so the longer one always has the larger square. Comparing the two squares gives the same answer, and it stays in whole numbers, with no rounding.

So the test is `dx * dx + dy * dy <= r * r`. The left side is called the squared distance.

### Every pair

One circle's count says nothing about the next. A point may be in both, in one, or in neither. So each circle starts from zero and goes through all the points again.

The picture below does this for two circles and four points. Watch the grid: a cell turns green when its number is at most the limit of its row. The count of a row is its number of green cells.

<figure data-figure="every-pair"></figure>

Circle A counts 3 and circle B counts 2. The point (9, 6) is in both, so it counts twice, once in each row.

### Why it's correct

Each pair of a circle and a point gets one exact test, and no pair is skipped. A point listed twice is tested twice, so both copies count.

The comparison must be "at most", not "less than". On `points = [[0, 0], [3, 4]]` with the circle `[0, 0, 5]`, the second point sits exactly on the edge. The picture below shows the strict version losing it.

<figure data-figure="edge-lost"></figure>

### Cost

For `p` points and `q` circles there are `p × q` tests, and each takes constant work. That is O(p × q) time. At the limits it is 500 × 500 = 250,000 tests, which is quick, so nothing cleverer is needed here.

Besides the answer, we store only a few numbers. That is O(1) space.

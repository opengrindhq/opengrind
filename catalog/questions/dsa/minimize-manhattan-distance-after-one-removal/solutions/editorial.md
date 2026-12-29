## Remove each point and check every pair

Removing a point helps only if it takes the farthest pair apart. But with many points, we don't know which pair is farthest, or how far apart the next pair is.

The simplest way is to try everything. Take one point away and measure every pair that is left. Keep the largest distance. Then put the point back and try the next one. The smallest of those largest distances is the answer.

The picture below does this on the first example. The tinted walk joins the farthest pair left after each removal.

<figure data-figure="every-removal"></figure>

Only removing C helps, and it leaves 4. This is correct, because every removal is tried. But each of the `n` removals measures about `n²` pairs. That is O(n³) time and O(n) space, far too slow for 100,000 points.

## Try only the extreme points

Measuring pairs is the slow part. A distance is made of two gaps, one in x and one in y. Could one number per point stand in for both?

Write `x + y` on every place of the map. A step right adds one, and so does a step up. So when a walk goes right and up, `x + y` counts every step. On a walk that goes right and down, some steps cancel out. There `x - y` counts every step instead. The picture below shows one walk of each kind.

<figure data-figure="two-walks"></figure>

Walk between any two points, starting from the left one. The walk goes right and up, or right and down. So one of the two numbers changes by exactly the distance. The other never changes by more.

That means the distance is the larger of the two changes. The farthest pair of all is then the larger of two spreads: highest minus lowest `x + y`, and highest minus lowest `x - y`. No pairs are needed.

### Who is worth removing?

A spread is set by its two ends. The picture below works out both numbers for each point and finds the four ends.

<figure data-figure="ends"></figure>

A point that holds no end can go, and both spreads stay as they were. Removing it is never better than removing any other point. So at most four points are worth trying, however long the list is.

The next picture tries them. Watch the blue stretch on each line: it shrinks only when an end goes.

<figure data-figure="try-ends"></figure>

Removing C shortens both lines, and the larger spread left is 4. That is the same answer as before, with three removals tried and no pair measured.

### Why nothing is missed

Every removal is either tried or changes nothing. If two points share an end, removing either leaves the other there, so that spread stays. That is why the code tries only one of them for each end.

Both numbers need their ends tried. The picture below tries only the ends of `x + y`, on `points = [[8, 15], [9, 11], [3, 10], [10, 4]]`.

<figure data-figure="only-sums"></figure>

It returns 13, but removing D gives 10.

### Cost

Working out the two numbers takes one pass. Each of the four candidates takes one more pass to measure what is left. That is O(n) time. The two lists of numbers take O(n) space.

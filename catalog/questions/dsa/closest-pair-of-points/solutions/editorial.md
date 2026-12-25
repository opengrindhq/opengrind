Any two points could be the closest pair, and a list of 100,000 points has about 5 billion pairs. The hard part is ruling out most of them without measuring them.

## Check every pair

Measure each point with every point after it, and keep the smallest squared distance. The picture below does this for the first example.

<figure data-figure="every-pair"></figure>

This is always right. Twice the points means four times the pairs, so it takes `O(n^2)` time. It keeps only one number, so `O(1)` space. For 100,000 points it is far too slow.

A shortcut looks tempting: sort by x, and measure only neighbours in that order. The next picture runs it on `x-neighbours-trap`.

<figure data-figure="neighbours-miss"></figure>

Sorting by x is still useful. It lets us cut the points in two.

## Sort by x and work in halves

Sort the points by x and cut the list in half. The closest pair is in the left half, in the right half, or has one point in each. Each half is a smaller copy of the same question. We keep cutting until three points or fewer are left, and measure those directly.

That leaves the pairs across the cut. They can't be skipped, as `cross-halves-trap` shows.

<figure data-figure="cut-missed"></figure>

Measuring all of them would be as slow as before. The insight is that the best distance from the halves tells us which points can still matter. If a point is that far from the cut line, every point on the other side is at least that far from it.

<figure data-figure="halves"></figure>

The points near the line are called the strip. Here it holds three points, and they contain the answer, 5.

The strip can still hold every point, so we also use y. Take the strip's points from lowest to highest. Measure each one with the points after it, until the y gap alone is too big. The next picture shows this on the second example, where the strip leaves nobody out.

<figure data-figure="strip-in-y-order"></figure>

Six of the ten pairs were skipped here. On five points that saves little, since the halves did some measuring too. On a long list it saves almost everything, because each point meets only a few others before it stops. This picture shows why.

<figure data-figure="few-in-reach"></figure>

So a point is measured with at most seven points after it, however long the list is.

**Why it is correct.** A pair is skipped only when its x gap or its y gap alone makes it no closer than the best so far. Every other pair is measured, in a half or in the strip. Two copies of one point are 0 apart, wherever the cut falls. If it falls between them, both copies are on the cut line, so the strip measures them.

The strip must be in y order. If you only put one half's list after the other, without merging, the early stop skips pairs it shouldn't. The second example then gives 41 in place of 18.

**What it costs.** Each half returns its points already in y order, and merging two sorted lists takes one pass. So all the work at one level of cutting is about `n` steps. Halving 100,000 points down to three takes about 16 levels. That gives `O(n log n)` time, and the first sort costs the same. The sorted lists take `O(n)` space.

This method is known as divide and conquer.

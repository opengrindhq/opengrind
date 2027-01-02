## Try every pair as corners

Finding four corners is not enough. The box must also be free of every other point, and its edges count as part of it.

The simplest way tests every group of four points. Ten points make 210 groups. For each one, check that the four form a box, then look at every point for one that blocks it. That works here, but most groups form no box at all.

Two corners say almost as much as four. Take a lower-left corner `(x1, y1)` and an upper-right corner `(x2, y2)`. They fix the whole box, so the other two corners can only be `(x1, y2)` and `(x2, y1)`. We no longer search for them: we look them up.

So a pair of points must pass three tests:

1. The second point is further right and higher than the first. Otherwise the box has no width or no height, or the corners are swapped.
2. Both other corners are given points. Keep all the points in a hash set, which tells you at once whether a point is there.
3. No other point is inside the box or on an edge. Go through all the points and stop at the first one that blocks it.

The picture below tries one pair of the second example. It passes test 1 and fails test 2.

<figure data-figure="two-corners"></figure>

The next picture runs the whole third example, one step for each box that passes tests 1 and 2. Watch the two largest boxes: each has four corners, and each is blocked.

<figure data-figure="every-box"></figure>

### Why it's correct

Every box has exactly one lower-left and one upper-right corner. We try every pair in both orders, so each box with four corners is met exactly once. It counts only when no other point blocks it, so the largest area we keep is the answer.

If no box counts, `best` still holds its starting value, `-1`. That covers a list with fewer than four points too.

### The edges

The third test must use `<=`, not `<`. With `<`, a point on an edge goes unnoticed. But `<=` also finds the four corners themselves, so leave them out. A point is a corner when its `x` is `x1` or `x2` and its `y` is `y1` or `y2`.

The picture below shows the slip on the test `edge-point-skipped`.

<figure data-figure="edge-ignored"></figure>

### Cost

There are about n² ordered pairs, and each may need a look at all n points. That is O(n³) time. With ten points it is at most 1,000 looks.

Testing groups of four would be O(n⁵). For ten points both are instant, so the pairs mostly save you code: nothing has to work out which point is which corner.

The hash set takes O(n) space. The C++ and Java code use a 101 by 101 grid of true and false instead, since coordinates stop at 100. The largest area is 100 × 100 = 10,000, so an ordinary integer holds it.

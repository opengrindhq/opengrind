## Try every four points

A rectangle needs four corners, and the list doesn't say which points belong together.

The simplest way is to test every group of four. The sides are parallel to the axes, so two corners share the left x value and two share the right one. In the same way, two share the bottom y value and two the top. Sort the four x values and the four y values, and each list must split into two equal pairs.

The picture below runs this on the first example. Green values have an equal partner and red ones don't.

<figure data-figure="every-four"></figure>

Nothing is skipped, so the smallest area found is the answer. But 500 points make about 2.6 billion groups. That is O(n⁴) time and O(1) space, which is far too slow.

Most of that work is wasted. After two points, we are still guessing the third and the fourth.

## Check the other two corners for each diagonal pair

Two opposite corners already fix the whole rectangle. If they are `(x1, y1)` and `(x2, y2)`, the other two corners must be `(x1, y2)` and `(x2, y1)`. No other places would do.

So don't search for those two corners. Ask whether they are there. Put every point in a hash set, a store that says at once whether it holds an item. Then go through every pair of points as opposite corners, and look up the other two.

The picture below runs this on the first example. Watch the two spots that complete the box. The grid beside it has a cell for every pair.

<figure data-figure="opposite-corners"></figure>

The rectangle turned up twice, because it has two diagonals. The second time changes nothing, since we keep only the smallest area.

### Pairs that line up

Two points with the same x or the same y can't be opposite corners. The box between them has no width or no height.

The code must rule them out, because the lookups won't. For `(0, 0)` and `(0, 5)`, the "other two corners" are the same two points, and both are in the set. Without the test, the code would record an area of 0. On the points `[[1, 1], [1, 4], [5, 1], [5, 4], [1, 7], [5, 7]]` it returns 0, but the answer is 12.

### Why nothing is missed

Every rectangle has a pair of opposite corners, and we try every pair. When we reach that pair, its other two corners are in the set, so its area is counted. And an area is recorded only when all four corners are there, so no false rectangle gets in.

That second part needs both lookups. The picture below runs a version that checks only one corner, on `[[0, 0], [2, 2], [0, 2]]`.

<figure data-figure="one-corner"></figure>

One more slip hides in the starting value. If the best area starts as a huge number, that number comes back when there is no rectangle. Return 0 in that case.

### Cost

There are about `n² / 2` pairs, and each takes at most two lookups. So this is O(n²) time: 124,750 pairs for 500 points. The set holds every point once, which is O(n) space.

## Check every pair of points

A good partner is high, close enough, and yet as far away as the limit allows. These pull against each other, so no single rule picks it.

The simplest way is to try every pair. Take one point as the earlier one and pair it with each point after it. The points are in order of `x`, so the gap is just the later `x` minus the earlier one. Stop as soon as a gap is more than `k`: every point after that is further still.

The picture below walks the fourth example. Each step fills one row of the grid of pairs.

<figure data-figure="every-pair"></figure>

It is correct, because the only pairs skipped are too far apart. But when `k` is large, every pair counts. With 100,000 points that is about 5 billion pairs: O(n²) time and O(1) space.

## Keep a heap of earlier points and skip the ones that are too far

Write the value of a pair without the absolute value, then group it by point:

`y_i + y_j + x_j - x_i = (y_i - x_i) + (y_j + x_j)`

**Each point adds a fixed amount, whoever it is paired with.** Call `y - x` its early score, for when it is the earlier point. Call `y + x` its late score, for when it is the later one.

So stand at a later point. Its late score is the same for every partner. The best partner is the one with the highest early score, among the points in reach.

A max-heap keeps its highest item on top. Put each early score in as we pass. Before reading the top, check that it is in reach, and throw it away if it is not. Since `x` only grows, it can never come back in reach.

<figure data-figure="heap"></figure>

An old score deeper in the heap does no harm, because only the top is read. But without the check on the top, `points = [[0, 100], [10, 0], [11, 0], [12, 0]]` with `k = 2` returns 112. The answer is 2.

Each score goes in once and comes out at most once, at O(log n) each. That is O(n log n) time and O(n) space.

## Keep a queue of useful earlier points

Look at the last step of the heap. It still holds the -3 of point 2, which was no use once point 3 arrived with a 1.

**Once a newer point has an early score at least as high, the older one is never needed again.** The older one is further left, so it goes out of reach first. Any later point that can reach it can reach the newer one too.

So drop those older points the moment they are beaten. The scores left fall from oldest to newest, and the front is always the highest.

We add and drop at the back, and let the front go when it is out of reach. A list open at both ends is a deque. One kept in falling order like this is called a monotonic deque.

The picture below runs it on the same points. Watch point 3: it knocks out point 2, waits its turn, then reaches the front and makes the best pair.

<figure data-figure="deque"></figure>

### Why nothing is missed

A point leaves the deque for one of two reasons. It is out of reach for good, or a newer point scores at least as much. Neither kind is needed again, so the front is the best partner in reach.

Dropping the beaten points is not just tidying up. Leave them in, and the front is only the oldest point, not the highest. On the example above, that returns 15 instead of 16.

One new point can also push several points out of reach at once. Letting go of only one is a bug. On `points = [[0, 3], [4, -2], [9, 7]]` with `k = 4`, it returns 10, but the answer is 5.

### Cost

One step may drop many points. But each point goes in once and comes out at most once, so all the drops together are at most `n`. That is O(n) time, however large `k` is, and O(n) space.

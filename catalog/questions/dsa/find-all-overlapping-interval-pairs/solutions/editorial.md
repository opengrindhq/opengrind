## Check every pair

Any two intervals in the list might overlap, and the list's order tells us nothing about time.

The simplest way is to ask about every pair. Two intervals overlap when each one starts before the other one ends. That is two comparisons.

The picture below does this for six intervals. Each step takes one interval and compares it with every interval after it in the list. In the grid, that fills one row.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. Each pair is met once, with the smaller index first, which is the form the answer wants. The comparisons say "before", never "at or before", so intervals that only touch don't count.

For 2,000 intervals that is about 2 million pairs. It is O(n²) time, and O(1) space beside the answer. The work is the same even when nothing overlaps.

## Sort by start and sweep

Most of those checks ask about intervals that are far apart in time. It helps to take the intervals in the order they start.

Stand where one interval starts. Everything before it in that order has already started. So the two comparisons become one: is the earlier interval still running?

<figure data-figure="one-question"></figure>

The red interval shows the second half of the idea. It has ended by now, and every interval still to come starts now or later. So it can't overlap any of them, and we never ask about it again.

That gives the method:

1. Sort the indices by start time.
2. Keep a list of the intervals that may still be running, called the active list.
3. At each interval, drop the ones that ended by its start.
4. Pair the current interval with each one left, then add it to the list.

Walking through time like this is called a sweep. In the picture below, watch the crossed-out bars. Their cells in the grid stay blank from then on.

<figure data-figure="sweep"></figure>

The first approach asked about all 15 pairs. The sweep asks about 10 here, and the gap grows with the list. In a list of 2,000 where each interval overlaps only the next, it asks about 4,000 times, not 2 million.

### Why nothing is missed

Take any pair that overlaps. The one that starts first is still running when the other one starts. So it hasn't been dropped, and the pair is recorded then.

Every recorded pair is also real. Both have started, and the earlier one hasn't ended. If two intervals start together, either may come first, and both are running at that moment.

### Two near misses

**Keeping an interval that only touches.** An interval that ends exactly at the current start must be dropped. The picture below keeps it, on `[[1, 3], [3, 5], [5, 7]]`.

<figure data-figure="touching"></figure>

**Comparing neighbours only.** In `[[0, 10], [2, 3], [5, 7], [9, 12]]`, the first interval overlaps all three others. Comparing each interval with just the one before it finds only the pair `[0, 1]`.

### Cost

Sorting takes O(n log n) time. At each interval, every one we ask about is either dropped or paired. Each interval is dropped at most once, and each pairing adds one pair to the answer. So with `k` overlapping pairs, the total is O(n log n + k).

If every interval overlaps every other, `k` is about n²/2. No method can avoid that, since all those pairs must be returned. The order and the active list take O(n) space.

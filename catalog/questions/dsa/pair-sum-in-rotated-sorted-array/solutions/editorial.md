## Check every pair

Two values may add up to `k`, but we don't know which two. The simplest way is to try them all: add every pair of positions and stop when a sum equals `k`.

The picture below does this on the fourth example, where `k` is 14. The triangle beside the list has one cell for each pair.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But a miss rules out only the pair just added. A list of 10,000 values has about 50 million pairs. That is O(n²) time and O(1) space. It also makes no use of the order in the list.

## Find the smallest, then walk inward

Suppose the list were sorted. Add its smallest and largest values. If the sum is too big, the largest value is too big with any partner, because it was just paired with the smallest one. So it can go. If the sum is too small, the smallest value can go in the same way. One sum rules out one value and every pair it was in.

But this list is rotated, so its two ends need not be the smallest and the largest. The picture below walks in from the ends anyway, on `arr = [12, 15, 2, 5, 9]` with `k = 7`. Watch the 5: it is dropped because it is too big with 12, but its partner is 2.

<figure data-figure="ends-as-given"></figure>

The order isn't lost, though. A rotated list climbs, falls once, then climbs again. The value after the fall is the smallest. (Rotated by zero, it never falls, and the first value is the smallest.) Start at the smallest, wrap from the end to the front, and the values come out sorted. So first we find it, in one pass.

<figure data-figure="find-smallest"></figure>

Now walk as if the list were sorted. `lo` and `hi` count steps on from `start`, the position of the smallest value. So their values are at positions `(start + lo) % n` and `(start + hi) % n`. The remainder, `% n`, does the wrapping, so nothing in the list has to move.

The picture below runs this on the fourth example again. The triangle now lists the values in sorted order. Watch the high pointer go from position 0 round to position 4.

<figure data-figure="walk-in"></figure>

Moving two positions toward each other like this is called two pointers. The first approach needed ten sums here, and this one needs four.

### When there is no pair

The walk stops when one value is left. The condition is `lo < hi`, not `lo <= hi`. In the second example, `k` is 30 and the last value left is 15. One more step would add 15 to itself and wrongly return true.

<figure data-figure="no-pair"></figure>

### Why nothing is missed

A value is dropped only when it fails with its best partner still in play. Too small a sum means even the largest partner wasn't enough. Too big a sum means even the smallest partner was too much. So neither value of a pair that works can be dropped while the other is still in play.

### Cost

Finding the smallest value takes one pass. The walk drops one value for each sum that misses, so it takes at most `n - 1` sums. Together that is O(n) time. Only a few positions and values are stored, so it is O(1) space.

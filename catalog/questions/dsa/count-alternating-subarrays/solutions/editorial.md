## Extend from every starting position

Alternating subarrays overlap, so a short list hides many of them. The list `1, 0, 1` alone holds six: three single values, two pairs and the whole list.

First, the simple way. Pick a start and walk right while each value differs from the one before it. Each value we reach ends one more alternating subarray. At a repeat, stop, because every longer subarray from this start holds that repeat too.

The picture below runs this on the third example, `[1, 0, 0, 1, 0, 1]`. The grid has a cell for every subarray: its row is where it starts, its column is where it ends. Each step settles one row.

<figure data-figure="every-start"></figure>

The answer is 13. It is correct because every start is tried, and each walk counts every alternating subarray from its start.

But look at how often the same values are read. Four of the six walks go over the last `1`. If 100,000 values alternate all the way, the walks reach about 5 billion values. This is O(n²) time and O(1) space, which is too slow.

## Carry the alternating run count forward

Count the subarrays by their last value instead of their first. How many alternating subarrays end at one particular position?

**The value differs from the one before.** Take each alternating subarray that ended one position back. This value makes it one longer, and it still alternates. The value alone is one more. So the count is one more than it was at the position before.

**The value repeats the one before.** Any subarray that reaches back from here holds both equal values. Only the value alone is left, so the count is 1.

One comparison gives the count, so we never walk over a stretch again. The picture below reads the same list. Watch the blue cells: each one gains a green cell beside it, and the value alone adds one below.

<figure data-figure="by-last-value"></figure>

The counts are 1, 2, 1, 2, 3 and 4. They add up to 13, the same answer with one visit to each value.

### Why nothing is missed

Every subarray has exactly one last value, so it sits in exactly one column of the grid. Each column adds its alternating subarrays and nothing else. So none is missed and none is counted twice.

### The reset is to 1

On a repeat, it is tempting to set the count back to 0. But a single value is alternating by itself, so the count goes back to 1. The list `[0, 0, 0]` shows why: its answer is 3, one for each value.

### Cost

Each value is read once with constant work, so this takes O(n) time. We keep only the count and the total, so it takes O(1) space.

When all `n` values alternate, the counts are 1, 2, 3 and so on up to `n`. They add up to `n × (n + 1) / 2`, which is 5,000,050,000 for 100,000 values. That is too big for a 32-bit integer, so keep the total in a 64-bit one.

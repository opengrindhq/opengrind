## Longest chain

When two intervals share a stretch, one of them must go. But which one? The wrong choice can leave us removing more later.

It helps to count the other way round: removing the fewest is the same as keeping the most. The intervals we keep don't overlap, so they form a chain along the line. Each one starts at or after the end of the one before.

So find the longest chain. Sort the intervals by where they end. For each one, look at every earlier interval that ends at or before its start. Take the longest chain among those and add one. If there are none, the chain is 1.

The picture below runs this on the fourth example, with each interval drawn as a bar. A hollow dot means the bar stops there without covering that point, so two bars may touch. Watch the green part at each step: only bars that finish inside it can come before the blue one.

<figure data-figure="chain"></figure>

The longest chain has 3 of the 6 intervals, so 3 must be removed.

This is correct, because it tries every possible interval before each one. But 100,000 intervals make about 5 billion pairs to look at. That is O(n²) time, with O(n) space for the chain lengths. We need a way to choose without comparing every pair.

## Keep the interval that finishes soonest

Three of those intervals, `[1, 4]`, `[3, 5]` and `[0, 7]`, all cover the stretch from 3 to 4. Only one can stay. The picture below compares the room each would leave for the intervals that come later.

<figure data-figure="room"></figure>

Only the end matters. Whatever fits after a later end also fits after an earlier one. So keep the interval that finishes first.

That turns the search into one pass. Sort by end and remember one number, `last_end`, where the last kept interval ends. If the next interval starts at or after `last_end`, keep it and move `last_end` to its end. Otherwise it overlaps, so it goes.

Watch the closed part grow in the picture below. Each interval is compared with its edge and with nothing else.

<figure data-figure="walk"></figure>

Making the choice that looks best now, and never going back, is called a greedy algorithm.

### Why it is safe

Take any best set of intervals, and look at its first one. Swap it for the interval that finishes first of all. The new one ends no later, so it overlaps nothing else in the set, and the count is the same. Now repeat the argument on the intervals that start at or after that end.

One comparison is enough because of the sort. Every interval still to come ends at `last_end` or later. If it also starts before `last_end`, it must overlap the last kept one.

### Two near misses

Sorting by start instead looks just as natural. The picture below runs it on `[[1, 10], [2, 3], [4, 5]]`, where a long interval starts first.

<figure data-figure="by-start"></figure>

The other slip is testing `start > last_end`. Intervals that only touch don't overlap, so `[[5, 9], [9, 12], [12, 20]]` needs no removals. The strict test removes one.

### Cost

Sorting takes O(n log n) time. The pass after it does constant work for each interval, so the sort decides the total. The sorted copy takes O(n) space.

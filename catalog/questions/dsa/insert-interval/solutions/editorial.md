## Add the interval, sort, and merge everything

Draw each interval as a bar on a number line. The new bar may reach none of the list's bars, one bar, or a whole run of them. Bars that only touch it at an end count too.

The simplest plan ignores that the list is sorted. Put the new interval in the list and sort everything by start again. Then walk the sorted list once, keeping groups. A bar that starts at or before the last group's end shares a point with it, so it joins, and the group's end becomes the larger of the two ends. A bar that starts after that end starts a new group.

The picture below walks the first example. The arrow marks the new interval, now sorted in among the others. Watch the green group grow, then turn grey once a gap opens after it.

<figure data-figure="add-and-sort"></figure>

It is correct, and the walk itself is cheap. The cost is the sort: O(n log n) time, and O(n) space for the sorted copy and the answer. But the list was sorted already, and only one interval was new. Sorting it all again throws that away.

## One pass in three parts

The list is sorted by start, and no two of its bars share a point. So as we go along the list, the ends rise too. That splits the list into three runs:

1. Bars that end before the new interval starts. They are left of it, and stay as they are.
2. Bars that share a point with it. They sit next to each other, in one run.
3. Bars that start after the merged interval ends. They are right of it, and stay as they are.

So keep the new interval as `start` and `end`, and walk the list once, with `i` on the bar being looked at.

1. While the bar ends before `start`, copy it to the result.
2. While the bar starts at or before `end`, merge it. `start` becomes the smaller of the two starts, and `end` the larger of the two ends. Then add `[start, end]` to the result.
3. Copy every bar that is left.

The picture below walks the same example. The green stretch is the new interval as it grows. Watch where part two stops: the next bar starts after the green ends.

<figure data-figure="three-parts"></figure>

The walk copies `[0, 1]`, merges three bars into the new interval to make `[3, 11]`, and copies the last two without a single comparison.

### Why nothing is missed

Part one stops at the first bar that does not end before `start`. The ends rise along the list, so no later bar ends before `start` either. A bar in part two therefore ends at or after `start` and starts at or before `end`. That is exactly when two intervals share a point.

Part two stops at the first bar that starts after `end`. Every later bar starts later still, because the list is sorted by start. So none of them can reach back to the merged interval, and none needs a check.

### Two easy slips

Touching counts as sharing a point. Compare with `<` in part one and `<=` in part two. With the comparisons the other way round, `[1, 3]` and the new interval `[3, 5]` stay apart, but the answer is `[[1, 5]]`. The test `touch-at-start` catches this.

Merge with a loop, not once. The new interval `[3, 9]` reaches `[4, 5]` and `[7, 8]` in `[[1, 2], [4, 5], [7, 8], [10, 11]]`. Merging only the first leaves `[7, 8]` apart. The test `merge-several-middle` catches this.

### Cost

Each bar is looked at once, in one of the three parts, so the time is O(n). The result holds up to n + 1 intervals, so the space is O(n). Beyond the result, only `start`, `end` and `i` are kept.

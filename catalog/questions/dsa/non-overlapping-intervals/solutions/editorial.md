## Longest chain

Sort by end point. For each interval, find the longest run of non-overlapping intervals that ends with it. To do that, look at every earlier interval that finishes at or before this one starts, and extend the best of them. The number of intervals that can stay is the longest run; the answer is everything else. This is O(n²) after sorting, and it is correct, but with 100,000 intervals it is far too slow.

## Keep the interval that finishes soonest

Sort by end point, then walk the list. Keep an interval when its start is at or after the end of the last kept one. Remove the rest.

Why it is safe: among the intervals still available, the one that finishes first leaves the most room for the rest. Swapping it for a later-finishing interval never lets you keep more. Each interval is looked at once after the sort, so the cost is O(n log n).

Take `[[4, 6], [1, 3], [2, 5], [6, 8]]`. Sorted by end: `[1, 3]`, `[2, 5]`, `[4, 6]`, `[6, 8]`.

| Interval | Start | Last kept end | Decision |
|---|---|---|---|
| [1, 3] | 1 | none | keep, last end = 3 |
| [2, 5] | 2 | 3 | start is before 3: remove |
| [4, 6] | 4 | 3 | start is at or after 3: keep, last end = 6 |
| [6, 8] | 6 | 6 | touches at 6, not an overlap: keep, last end = 8 |

One interval removed.

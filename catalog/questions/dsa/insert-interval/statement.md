You get a list of intervals. Each interval `[start, end]` covers every point on the number line from `start` to `end`, both included. The list is sorted by `start`, and no two of its intervals share a point.

You also get one new interval, `new_interval`. Add it to the list, and merge it with every interval it shares a point with into one interval that covers them all. Intervals that only touch at an end share that point, so `[1, 3]` and `[3, 5]` merge into `[1, 5]`.

<figure data-figure="question"></figure>

Return the new list, still sorted by `start`, with no two intervals sharing a point. The list may be empty: then the answer is just the new interval.

## Constraints

- `0 <= intervals.length <= 10^4`
- `intervals[i]` has exactly two values, `start` then `end`.
- `0 <= start <= end <= 10^5` for every interval, the new one included.
- `intervals` is sorted by `start`, and no two intervals share a point.

You are given a list of intervals. Each interval is a pair `[start, end]` with `start <= end`.

Two intervals overlap when they share at least one point. Intervals that only touch at an end point also overlap: `[2, 5]` and `[5, 6]` overlap at 5. An interval is a stretch of the number line, so `[1, 2]` and `[3, 4]` do not overlap, even though 2 and 3 are neighbouring whole numbers.

<figure data-figure="question"></figure>

Combine every group of overlapping intervals into one interval that covers all of them. Return the resulting intervals, ordered by their left ends, so that no two of them overlap. Intervals that do not overlap anything are returned as they are.

## Constraints

- `1 <= intervals.length <= 10^4`
- `intervals[i].length == 2`
- `0 <= start <= end <= 10^4`

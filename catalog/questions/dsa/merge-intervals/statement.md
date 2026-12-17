You are given a list of intervals in any order. Each interval `[start, end]` covers every point on the number line from `start` to `end`, both included. The same interval may appear more than once.

Two intervals overlap when they share at least one point. So `[2, 5]` and `[5, 6]` overlap at 5, but `[1, 2]` and `[3, 4]` do not overlap.

<figure data-figure="question"></figure>

Join overlapping intervals into one interval that covers them all, until no two overlap. Return the intervals that are left, from the smallest start to the largest.

## Constraints

- `1 <= intervals.length <= 10^4`
- `intervals[i].length == 2`
- `0 <= start <= end <= 10^4`

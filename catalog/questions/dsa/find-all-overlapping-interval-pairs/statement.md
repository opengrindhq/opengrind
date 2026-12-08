Given a list of time intervals, find every pair of intervals that overlap, and return those pairs.

Interval `i` runs from `intervals[i][0]`, its start, to `intervals[i][1]`, its end. Two intervals overlap when they share some stretch of time, so each one starts before the other one ends. Intervals that only meet at a single moment, where one ends exactly as the other begins, do not overlap.

Return each overlapping pair as `[i, j]` with `i < j`, where `i` and `j` are indices into `intervals`. The pairs may come back in any order. If no two intervals overlap, return an empty list.

## Constraints

- `1 <= intervals.length <= 2000`
- Each `intervals[i]` has exactly two values, a start and an end.
- `0 <= start < end <= 10^9`

Imagine a straight line of positions. You get a list `intervals` of pairs. Each `intervals[i] = [start, end]` marks the half-open stretch from `start` up to, but not including, `end` as covered on day `i`.

Walk through the days from first to last. For each day, count the positions in its stretch that no earlier day has covered, and report that count. A position covered again on a later day is never counted twice. Return the list of these counts, one per day, in the same order as the days.

## Constraints

- `1 <= intervals.length <= 10^5`
- Each `intervals[i]` has exactly two values, `start` and `end`
- `0 <= start < end <= 10^9`

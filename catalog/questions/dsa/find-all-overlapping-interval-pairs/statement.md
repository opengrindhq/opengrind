You are given a list `intervals`. Interval `i` starts at `intervals[i][0]` and ends at `intervals[i][1]`.

Two intervals **overlap** when they share some stretch of time. If one ends at the exact moment the other starts, they only touch, and that is not an overlap.

<figure data-figure="question"></figure>

Find every pair of intervals that overlap. Return each pair as `[i, j]` with `i < j`, where `i` and `j` are indices into `intervals`, counting from 0.

Return the pairs in any order. If no two intervals overlap, return an empty list.

The intervals come in any order, and two of them may have the same times.

## Constraints

- `1 <= intervals.length <= 2000`
- `intervals[i].length == 2`
- `0 <= intervals[i][0] < intervals[i][1] <= 10^9`

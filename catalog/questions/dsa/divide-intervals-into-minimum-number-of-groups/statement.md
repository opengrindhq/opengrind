You are given a collection of closed intervals `intervals`, where each interval `[left, right]` covers all integers from `left` through `right` inclusive.

Partition the intervals into the smallest number of groups so that no two intervals placed in the same group share any points. Intervals share a point even if they only touch at an endpoint (for instance, `[2, 4]` and `[4, 7]` overlap).

Return the fewest groups necessary.

## Constraints

- `1 <= intervals.length <= 10^5`
- `intervals[i].length == 2`
- `1 <= intervals[i][0] <= intervals[i][1] <= 10^6`

You are given `intervals`, a list in which `intervals[i] = [start_i, end_i]`. Every start value is different from all the other start values.

For an interval `i`, call an interval `j` a follower of `i` when `start_j` is at least `end_i`. The partner of `i` is the follower whose start is the smallest. An interval may be a follower of itself.

Return an array whose entry `i` is the index of the partner of interval `i`, or `-1` if interval `i` has no follower.

## Constraints

- `1 <= intervals.length <= 2 * 10^4`
- `intervals[i].length == 2`
- `-10^6 <= start_i <= end_i <= 10^6`
- Every start value is unique.

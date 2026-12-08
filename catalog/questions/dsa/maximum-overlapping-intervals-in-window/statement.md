You are given a list of intervals. Interval `i` is `[start, end]`, and it covers every whole number from `start` to `end`, both included. You are also given a whole number `k`.

A window of size `k` runs from an integer `t` to `t + k`, both included. The value of `t` can be any integer, even one before every interval. An interval overlaps a window when the two share at least one whole number.

Return the largest number of intervals that overlap one window.

## Constraints

- `1 <= intervals.length <= 10^5`
- `intervals[i].length == 2`
- `0 <= intervals[i][0] <= intervals[i][1] <= 10^9`
- `0 <= k <= 10^9`

A target is hit by poison at certain seconds. A poison strike at second `t` keeps the target poisoned for `duration` seconds: every second from `t` through `t + duration - 1`, both included. A strike that lands while the target is still poisoned resets the timer. The poison then ends `duration` seconds after the new strike, not after the old one.

You are given `time_series`, the seconds of the strikes in non-decreasing order, and the integer `duration`. Several strikes can land in the same second.

Return the total number of seconds in which the target is poisoned. Each second counts once, however many strikes cover it.

## Constraints

- `1 <= time_series.length <= 10^4`
- `0 <= time_series[i], duration <= 10^7`
- `time_series` is sorted in non-decreasing order.

Poison strikes land on a target at certain seconds. A strike at second `t` poisons the target for `duration` seconds: every second from `t` through `t + duration - 1`. If a strike lands while the target is still poisoned, the timer starts again. The poison then lasts `duration` seconds from the new strike.

<figure data-figure="question"></figure>

You are given `time_series`, the seconds when the strikes land, in non-decreasing order, and the integer `duration`. Several strikes can land in the same second. The duration can be 0, and then no second is poisoned.

Return the total number of seconds in which the target is poisoned. Each second counts once, however many strikes cover it.

## Constraints

- `1 <= time_series.length <= 10^4`
- `0 <= time_series[i], duration <= 10^7`
- `time_series` is sorted in non-decreasing order.

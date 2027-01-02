Each meeting is a pair `[start, end]`. It is active from `start` up to, but not including, `end`. Meetings can overlap, repeat, and come in any order.

Given an integer `x`, find every window of time in which exactly `x` meetings are active at once.

<figure data-figure="question"></figure>

Return each window as `[start, end]`. `start` is the moment the active count becomes `x`. `end` is the first moment after it when the count is no longer `x`.

If one meeting ends just as another begins, the count can stay at `x` across that moment. That is one window, not two.

Return the windows sorted by `start`. If exactly `x` meetings are never active at once, return an empty list.

## Constraints

- `1 <= meetings.length <= 10^5`
- `meetings[i].length == 2`
- `0 <= meetings[i][0] < meetings[i][1] <= 10^9`
- `1 <= x <= 10^5`

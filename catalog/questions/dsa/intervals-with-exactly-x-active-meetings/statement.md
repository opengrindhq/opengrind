Each meeting is a pair `[start, end]`: meeting `i` runs from `meetings[i][0]` up to, but not including, `meetings[i][1]`. Meetings can overlap, repeat, or be listed in any order.

A meeting is active at a moment when that moment falls inside its time. Given an integer `x`, find every window of time in which exactly `x` meetings are active at once.

Return each window as `[start, end]`, where `start` is the first moment the active count becomes `x` and `end` is the first moment after it where the count is no longer `x`. Windows are maximal: if the count stays at `x` across a point where one meeting ends as another begins, that is one window, not two. Return the windows sorted by `start`. If no moment has exactly `x` meetings active, return an empty list.

## Constraints

- `1 <= meetings.length <= 10^5`
- `meetings[i].length == 2`
- `0 <= meetings[i][0] < meetings[i][1] <= 10^9`
- `1 <= x <= 10^5`

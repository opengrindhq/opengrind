An event runs from time `0` to time `event_time`. Inside it are `n` meetings, in order of start. Meeting `i` runs from `start_time[i]` to `end_time[i]`. No two meetings overlap, but one may start at the moment another ends.

You may move at most `k` meetings to new start times. A moved meeting keeps its length and its place in the order. It must stay inside the event and not overlap any other meeting.

Free time is a stretch of the event with no meeting in it. It can lie before the first meeting, between two meetings or after the last one. Return the length of the longest stretch of free time you can make, or `0` if the meetings fill the whole event.

<figure data-figure="question"></figure>

## Constraints

- `1 <= event_time <= 10^9`
- `2 <= n <= 10^5`, where `n` is the length of `start_time` and `end_time`
- `1 <= k <= n`
- `0 <= start_time[i] < end_time[i] <= event_time`
- `end_time[i] <= start_time[i + 1]` for `0 <= i <= n - 2`

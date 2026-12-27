You are given one day's meetings in `intervals`, and the length `duration` of a new meeting, in minutes. Times are minutes from midnight: 0 is the start of the day and 1440 is its end.

Each meeting is `[start, end]`. It is busy from `start` up to `end`, but not at `end` itself. So a new meeting may start at the minute another one ends, and may end at the minute another one starts.

Return the earliest start time at which the new meeting fits: it shares no time with any meeting in `intervals`, and it ends at or before 1440. If no start time works, return -1.

The meetings come in any order. They may overlap, the same meeting may appear more than once, and the list may be empty.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `0 <= intervals.length <= 10^5`
- `intervals[i]` is `[start, end]` with `0 <= start < end <= 1440`
- `1 <= duration <= 1440`

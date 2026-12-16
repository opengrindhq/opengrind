Each meeting is a time span `[start, end]`. It runs from `start` up to, but not including, `end`. A meeting needs a room for the whole of its span, and one room can hold only one meeting at a time.

Given the meetings, return the fewest rooms that let every meeting have a room while it runs. A room that is freed at the moment a meeting ends can be used by a meeting that starts at that same moment.

<figure data-figure="question"></figure>

## Constraints

- `1 <= intervals.length <= 10^4`
- `intervals[i].length == 2`
- `0 <= start < end <= 10^6`

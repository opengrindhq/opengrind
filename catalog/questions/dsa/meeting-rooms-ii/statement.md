You are given a list of meetings, `intervals`, where `intervals[i] = [start, end]`. Meeting `i` uses a room from `start` to `end`.

A room holds one meeting at a time. If one meeting ends at the moment another starts, they can use the same room.

<figure data-figure="question"></figure>

Return the fewest rooms needed to hold every meeting.

The meetings can come in any order, and some may have the same times.

## Constraints

- `1 <= intervals.length <= 10^4`
- `intervals[i].length == 2`
- `0 <= start < end <= 10^6`
- All times are whole numbers.

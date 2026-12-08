An employee is available for work on the days 1 through `days`. You are given `meetings`, a list of `[start, end]` pairs. Each pair is a meeting that is held on every day from `start` to `end`, both included. Meetings may overlap, and one day can hold several meetings.

Return the number of available days on which no meeting is held.

## Constraints

- `1 <= days <= 10^9`
- `1 <= meetings.length <= 10^5`
- `meetings[i].length == 2`
- `1 <= meetings[i][0] <= meetings[i][1] <= days`

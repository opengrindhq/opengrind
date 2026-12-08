Meetings run on one calendar day. Time is counted in minutes from midnight, so 0 is 00:00 and 1440 is midnight at the end of the day.

Each meeting is `[start, end]` and occupies the time from `start` up to `end`. Two meetings clash only if they share some time, so a meeting that ends at 700 does not clash with one that starts at 700.

Given the existing meetings in `intervals` and the length `duration` of a new meeting, return the earliest start time at which the new meeting fits inside the day, ending at or before 1440, without clashing with any existing meeting. If no start time works, return -1.

The meetings in `intervals` may come in any order and may overlap each other.

## Constraints

- `0 <= intervals.length <= 10^5`
- `intervals[i]` is `[start, end]` with `0 <= start < end <= 1440`
- `1 <= duration <= 1440`

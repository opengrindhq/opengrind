You are building a calendar that holds events. Each event starts at a moment `start_time` and ends at `end_time`. It covers the time from the start up to the end, not including the end moment itself.

A new event can be added only if it shares no moment with any event already on the calendar. Two events that meet exactly, so that one ends at the moment the other starts, do not share a moment and may both be added.

Implement the class `MyCalendar`:

- `MyCalendar()` creates an empty calendar.
- `book(start_time, end_time)` returns `true` and adds the event if it can be added. Otherwise it returns `false` and the calendar stays as it was.

## Constraints

- `0 <= start_time < end_time <= 10^9`
- At most 1000 calls will be made to `book`.

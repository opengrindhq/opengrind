A calendar keeps events. Each event is a half-open interval `[start_time, end_time)`: it includes `start_time` and stops just before `end_time`. Two events share a moment when that moment lies inside both.

Build a class `MyCalendarTwo`. It accepts a new event only if the event would not cause a triple booking, which is a moment that lies inside three events at once. A refused event is not added.

- `MyCalendarTwo()` starts an empty calendar.
- `book(start_time, end_time)` returns `true` and adds the event when it causes no triple booking. Otherwise it returns `false` and adds nothing.

## Constraints

- `0 <= start_time < end_time <= 10^9`
- At most `1000` calls to `book` are made.

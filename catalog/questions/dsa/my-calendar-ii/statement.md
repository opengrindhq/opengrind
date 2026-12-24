A calendar keeps events. An event runs from `start_time` up to `end_time`, and the end moment itself is not part of it.

Two events may share a moment, but three may not. A moment that lies inside three events is a triple booking. If one event ends exactly when another starts, they share no moment.

<figure data-figure="question"></figure>

Implement the class `MyCalendarTwo`:

- `MyCalendarTwo()` creates an empty calendar.
- `book(start_time, end_time)` adds the event and returns `true` if that causes no triple booking. Otherwise it returns `false` and the calendar stays as it was.

The same event may be asked for more than once. Each time counts as a separate event.

## Constraints

- `0 <= start_time < end_time <= 10^9`
- `start_time` and `end_time` are integers.
- At most 1000 calls are made to `book`.

You are building a calendar that books events. An event runs from `start_time` up to `end_time`, and the end moment itself is not part of it.

An event can be booked only if it shares no moment with any event already booked. If one event ends exactly when another starts, they share no moment, so both can be booked.

<figure data-figure="question"></figure>

Implement the class `MyCalendar`:

- `MyCalendar()` creates an empty calendar.
- `book(start_time, end_time)` books the event and returns `true` if it can be booked. Otherwise it returns `false` and the calendar stays as it was.

## Constraints

- `0 <= start_time < end_time <= 10^9`
- `start_time` and `end_time` are integers.
- At most 1000 calls are made to `book`.

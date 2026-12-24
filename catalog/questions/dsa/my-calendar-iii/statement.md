A calendar takes bookings, one at a time. A booking covers every moment from `start_time` up to, but not including, `end_time`. So two bookings do not overlap when one ends exactly where the other starts.

Bookings may overlap, and every booking stays on the calendar. After each new one, report how many bookings overlap at the busiest moment so far.

<figure data-figure="question"></figure>

Implement the class `MyCalendarThree`:

- `MyCalendarThree()` creates an empty calendar.
- `book(start_time, end_time)` adds the booking. Then it returns the largest number of bookings that cover any one moment, over the whole calendar.

## Constraints

- `0 <= start_time < end_time <= 10^9`
- `start_time` and `end_time` are integers.
- At most 400 calls are made to `book`.

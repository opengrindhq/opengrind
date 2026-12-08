A calendar takes bookings. Each booking is a span of time `[start_time, end_time)`: it covers every moment from `start_time` up to, but not including, `end_time`. Two spans that only meet at an end point do not overlap.

A moment covered by `k` bookings at once is a `k`-fold overlap. Every booking made so far stays on the calendar.

Implement the class `MyCalendarThree`:

- `MyCalendarThree()` starts with an empty calendar.
- `int book(int start_time, int end_time)` adds the booking, then returns the largest `k` such that some moment is covered by `k` bookings.

## Constraints

- `0 <= start_time < end_time <= 10^9`
- At most `400` calls are made to `book`.

## Pattern

Keeping the latest few rows of each group, in a set order.

## Key insight

Each passenger needs their own list, newest first. Number each passenger's bookings in that order, then keep only the first three. Same-day bookings need a second sort key, so no two bookings get the same place.

## Questions that lead there

1. In the example, how many bookings does passenger 1 have, and which three should come back?
2. Passenger 2 booked twice on 3 February. Which of the two is newer, and what tells you?
3. Why can't you simply take the three newest dates across the whole table?
4. What should happen to passenger 3, who has only one booking?
5. If you number each passenger's bookings from newest to oldest, which numbers do you keep?
6. What happens to the numbering when two bookings share a date? How could you make every booking get its own number?
7. How would you check your answer for passenger 1 by reading the table by hand?

## Traps

- **Ties on the same day.** Sorting by date alone can give extra rows or a random order at the cut-off. Ask: What happens at place three when two bookings share a date? Run `same-day-bookings`.
- **Dropping passengers with few bookings.** Filtering to busy passengers loses the rest. Ask: What should passenger 3 return in the example? Run `few-bookings`.
- **Sorting by booking_id.** Ids are assigned in order, but they may not follow the booking dates. Ask: Is the largest booking_id always the newest booking? Run `date-not-id-order`.
- **Filtering on more than three bookings.** A filter that removes passengers with exactly three bookings loses real rows. Ask: Should a passenger with three bookings keep all of them? Run `exactly-three`.

## Prerequisites

- Sorting rows by a date stored as text.
- Grouping rows by one column, here passenger_id.
- Counting rows that come before a given row in a sort order.
- Using a second sort column to break ties.

## Pattern

Keep the newest few rows of each group, with a second sort key for rows that tie.

## Key insight

The cut belongs inside each passenger's own bookings. Give every booking a number in its passenger's list, newest first, and let the higher booking_id go first on a shared day. No two bookings then share a number, so keeping numbers one to three never lets a fourth row in.

## Questions that lead there

1. Look at the bookings. Which one of passenger 5's four should go, and what tells you? (picture: desk)
2. Sort the whole table newest first and take three rows. Whose bookings are missing? (picture: overall)
3. What would give each passenger a count of their own, without losing a row? (picture: lists)
4. Booking 41 has the lowest id. Why does it come first in its list? (picture: lists)
5. Bookings 44 and 43 share a day. If equal days share a place, how many of passenger 5's bookings pass a cut at three? (picture: same-day)
6. What can we add to the sort so that each booking gets its own number, and 44 comes before 43? (picture: same-day)
7. Why can the filter on the number not sit in the same SELECT that computes it? Where does it go? (picture: cut)
8. Passenger 8 has only two bookings. Does the cut need a special rule for that? (picture: busy)
9. Without numbering: how many newer bookings can a booking have and still be in the top three? (picture: newer)

## Traps

- **One cut for the whole table.** The candidate sorts everything and takes three rows. Ask: "How many of passenger 5's bookings did you return?" Let them run `tie-at-the-cut`.
- **A shared place on a shared day.** The candidate ranks by day alone, so an extra booking passes the cut. Ask: "Four bookings on one day: how many come back?" Let them run `same-day-bookings`.
- **Trusting the ids.** The candidate sorts by booking_id and never looks at the day. Ask: "Is the highest booking_id always the newest booking?" Let them run `date-not-id-order`.
- **Dropping short lists.** The candidate first keeps only passengers with three bookings or more. Ask: "What should a passenger with two bookings return?" Let them run `few-bookings`.
- **Dropping lists of exactly three.** The candidate keeps only passengers with more than three bookings. Ask: "Should a passenger with three bookings keep all of them?" Let them run `exactly-three`.

## Prerequisites

- Sorting by more than one column, and in descending order.
- Dates as text in year-month-day form sort in date order.
- Grouping rows, and why a group collapses them to one row.
- What a window function is, at least in outline.

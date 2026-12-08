## Pattern

Counting distinct things per group, where a test decides which rows count toward each group.

## Key insight

A test in WHERE removes rows before the groups form, so a group with no passing rows disappears. Put the test inside each count instead, and every group that has any row stays in the answer.

## Questions that lead there

1. In the example, how many January bookings are worth more than 15.00? List them by booking number.
2. Which members made those bookings? How many different members is that?
3. Does a booking of exactly 15.00 count? What about one of 15.01?
4. Look at March in the example. What happens to it if you throw away the non-qualifying bookings before grouping?
5. Should a month where no booking qualifies appear in the answer? What should it show?
6. Where in your query does the fee test sit, and which rows does it decide?
7. If one member books three times in a month, how do you count the members once each?

## Traps

- **Counting a repeat customer once per booking.** The member count grows with each booking. Ask: 'In June, how many different members made the qualifying bookings when one of them booked four times?' Run `repeat-customer`.
- **Treating a fee of exactly 15.00 as qualifying.** The test uses the wrong edge. Ask: 'Is a fee of exactly 15.00 more than 15.00?' Run `threshold-edge`.
- **Dropping a month with no qualifying booking.** The month vanishes from the result. Ask: 'What should July show when none of its bookings is above 15.00?' Run `no-qualifying-month`.

## Prerequisites

- Grouping rows by a part of a date stored as text.
- Counting rows and counting distinct values.
- Using a CASE expression to make a value depend on a test.
- Knowing that WHERE filters rows before grouping.

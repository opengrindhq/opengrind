## Pattern

Comparing each row with the row for the day before it, when some days have no row at all.

## Key insight

Each reading must be compared with the reading one calendar day earlier. Find that day by its date, not by where the row sits in the table. Keep a day only when it is strictly warmer.

## Questions that lead there

1. Take 2 February in the example. Which reading is the day before it, and how did you find that reading?
2. Is the day before 2 February the row directly above it in the table? What would change if the rows were stored in another order?
3. Suppose a date has no reading in the table. What is the day before the next date, and what should happen to that next date?
4. Suppose two days in a row have exactly the same reading. Should the later day be reported? Which comparison decides it?
5. Which pairs of days did you actually compare? Did every compared pair cover exactly one calendar day?
6. How could you state the test for the day before so that the computer can check it on each pair of rows?
7. Put the tests together. Which dates should the result hold, and in what order should they come out?

## Traps

- **Comparing with the row above.** Ask: Which reading did you compare 4 April with, and what was its reading_id? Let them run `out-of-order-insert`.
- **Ignoring the missing day.** Ask: What is the day before 3 March, and does it have a reading? Let them run `missing-date-gap`.
- **Accepting equal temperatures.** Ask: Should a date that matches the day before be reported? Let them run `equal-temperature-pair`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- Joining a table to itself on a condition.
- Date arithmetic on text dates.
- The difference between strictly greater and greater than or equal.

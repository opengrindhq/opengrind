## Pattern

Two counts for each group, where a test decides what is counted but must not decide which groups appear: group every row, and put the test inside each count.

## Key insight

A test in WHERE removes rows before the groups form, so a month with no passing booking disappears. Inside a count, the same test only chooses what is counted, and every month with a booking stays. A failing booking adds 0 to a sum. In a distinct count it must be NULL, because a 0 would be counted as one more member.

## Questions that lead there

1. Here are five bookings. Which month is each one in, and whose fees are more than 15.00? (picture: two-questions)
2. Member 702 paid exactly 15.00 in October. Does that booking pass? (picture: two-questions)
3. Suppose we keep only the passing bookings with WHERE, then group by month. Which bookings are left, and which months do they give? (picture: filter-first)
4. What should November show, and at which clause did we lose it? (picture: filter-first)
5. We keep all five bookings this time. What could you write beside each one, so that adding it up gives the passing bookings? (picture: ones-and-zeros)
6. What does November add up to now, and why does it still have a row? (picture: ones-and-zeros)
7. October has three passing bookings. How many different members made them, and what would you write beside a failing booking so that its member is left out? (picture: who-passed)
8. What does the members count give if a failing booking holds 0 there instead of NULL? (picture: zero-or-blank)
9. Another way starts from a list of the months. Why is it safe to filter the bookings with WHERE there? (picture: list-then-match)

## Traps

- **Dropping a month where nothing passes.** The fee test sits in WHERE, so the month has no rows left to group. Ask: "What should July show when none of its fees is above 15.00?" Let them run `no-qualifying-month`.
- **Counting a fee of exactly 15.00.** The test is "at least" where the task says "more than". Ask: "Is 15.00 more than 15.00?" Let them run `threshold-edge`.
- **Counting a member once for each booking.** The members column repeats the bookings count. Ask: "One member booked four times in June. How many members is that?" Let them run `repeat-customer`.
- **Counting a failing booking as a member.** The members count turns a failing booking into 0, and the 0 is counted as a value. Ask: "Nothing passes in November. Which member did your query count there?" Let them run `mixed-months`.

## Prerequisites

- Grouping rows, and counting or adding up within each group.
- Using CASE to give a value that depends on a test.
- NULL: a count of a column skips it.
- WHERE runs before GROUP BY.
- Taking the month from a date stored as text.

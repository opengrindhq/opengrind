## Pattern

Counting the different people active on each day of a fixed run of dates: cut each time to its day, keep the days in the window, group by day, and count each person once.

## Key insight

Work with the day, not the time. Cut to its day, a check-in on the last day equals the end of the window, so it stays, and all the check-ins of one day fall in one group. Inside the group, count members, not rows. The window holds both of its ends, so its first day is 29 days before its last.

## Questions that lead there

1. Six check-ins: which day is each one on, and which of those days are in the window? (picture: day-of-each)
2. How do you turn a date and a time into the day alone, and why do we need that before grouping? (picture: day-of-each)
3. The window is 30 days and ends on 31 May. How many days do you go back to reach its first day? (picture: first-day)
4. If you go back 30 days, which check-in gets in that should not? (picture: first-day)
5. Member 8 came at 23:40 on 31 May. Does that text sort before or after the text '2026-05-31'? (picture: last-day)
6. What would you compare instead, so that the whole last day stays? (picture: last-day)
7. Three check-ins fall on 2 May. How many members is that, and what does a count of rows say? (picture: each-once)
8. How do you count member 7 once on 2 May? Does member 8 count on both days? (picture: each-once)
9. Nobody came on 15 May. Is there a row for it, and why? (picture: each-once)
10. Suppose you first list each day and member once. What is left to count? (picture: pairs-first)

## Traps

- **Counting rows, not members.** The count takes every check-in, so a member who comes back the same day is counted again. Ask: "How many check-ins are on 10 May, and how many members is that?" Let them run `repeat-visits`.
- **Reaching one day too far back.** The window goes back 30 days from its last day and takes in 1 May. Ask: "Count the days from 1 May to 31 May. How many are there?" Let them run `day-31-back`.
- **Comparing the whole text with a date.** Every check-in on the last day sorts after the bare date and drops out, whatever its time. Ask: "Which text sorts first, '2026-05-31' or '2026-05-31 23:59:59'?" Let them run `late-last-day`.

## Prerequisites

- Filtering rows by a range, and that `BETWEEN` includes both ends.
- Dates and times stored as text, and how two texts are compared.
- Grouping rows and counting within each group.
- The difference between counting rows and counting different values.

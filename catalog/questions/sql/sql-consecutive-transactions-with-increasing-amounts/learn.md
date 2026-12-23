## Pattern

Find unbroken runs of rows, called gaps and islands: compare each row with the row before it, mark the rows that start a run, and count the marks to give each run a number.

## Key insight

No column says which run a day belongs to, so we make one. A day continues a run only if the member's paid day before it is exactly one calendar day earlier and has a lower total. Every other day starts a run. A running count of the starts stays the same through a run and goes up at the next one, so all the days of a run share a number we can group by.

## Questions that lead there

1. Look at ANA's day totals (picture: by-eye). Which days form a run, and what breaks it on 4 May and on 6 May?
2. ANA pays twice on 3 May. What goes wrong if we compare payments, and what should we do first? (picture: day-totals)
3. Suppose we join every three days in a row that rise. What do we get for BEN's run of four days? (picture: three-days)
4. To test a day, we need the day before and its total on the same row. How can each row get them, without losing any row? (picture: day-before)
5. What does a member's first day get, and why does BEN's first day not see ANA's last one? (picture: day-before)
6. Which two tests must a day pass to continue the run? Which one does 7 May fail, and which one does 4 May fail? (picture: run-starts)
7. Each start is marked 1 and every other day 0. What does a running count of the marks give the days of one run? (picture: run-numbers)
8. Now the days of a run share a number. How do we get one row for each run, with its first and last day, and drop the short ones? (picture: one-row-each)
9. Leave out the date test, or let an equal total through. Which false run appears each time? (picture: wrong-tests)
10. Compare payments instead of day totals, or put all the members in one line. Who gets a wrong run? (picture: wrong-rows)

## Traps

- **Ignoring the missing day.** The candidate checks only that the total rises. Ask: "BR2 pays on 2 April and next on 4 April, and the total rises. Does the run go on?" Let them run `gap-breaks-run`.
- **Letting an equal total through.** The candidate starts a new run only when the total falls. Ask: "EQ9 has the same total on 2 and 3 May. Is that higher?" Let them run `equal-amounts`.
- **Mixing the members.** The candidate compares days in one line for everyone. Ask: "TW2's first day comes right after TW1's last day. What does your query compare it with?" Let them run `two-members-adjacent`.
- **Keeping members apart too late.** The candidate groups by member at the end, but sorts everyone together when looking at the day before. Ask: "MA1 and MB1 both pay on 2 October. Whose day is on the row above?" Let them run `members-same-days`.
- **Comparing payments, not days.** The candidate skips the day totals. Ask: "SD5 pays twice on 2 July. How many rows does that day have in your query?" Let them run `same-day-payments`.
- **Joining three days.** The candidate joins each day to the next two. Ask: "EQ9 has a run of four days. How many rows does your query give for it?" Let them run `equal-amounts`.

## Prerequisites

- Adding up a column for each group with `GROUP BY` and `SUM`, and testing groups with `HAVING`.
- Window functions, with `PARTITION BY` and `ORDER BY` inside `OVER`.
- `CASE` to turn a test into 1 or 0.
- Dates stored as text, and finding the day before one.

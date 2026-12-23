## Pattern

Comparing each row with a number taken from its own group: one summary row for each group, joined back to the rows, then a test on each row and a count of the rows that pass.

## Key insight

A count is only high or low next to others of its own kind. So work out one average for each kind, and put it beside every row of that kind. Then keep the rows strictly above their average, and keep the venues with more than one row left.

## Questions that lead there

1. Three venues and seven counts: venue 31 has 16 bookings and 4 complaints. What would you need to know to call either of them high? (picture: meet)
2. If you take one average over all seven counts, which kinds pass the test and which never do? (picture: one-average)
3. Venue 33 has the lowest count of every kind. Why does that one average let it in? (picture: one-average)
4. How do you get one average for each kind, and which rows go into the events average? (picture: kind-averages)
5. The averages have one row for each kind. What have you lost that the answer needs? (picture: beside)
6. How do you put each average beside the rows it belongs to, and how many rows come out? (picture: beside)
7. Which rows are above their average, and how many are left for each venue? (picture: test-and-count)
8. Venue 32 has one row left. Where does the condition that removes it go, and why there? (picture: test-and-count)
9. Venue 32's bookings are level with the average. Which sign keeps that row out? (picture: exact-test)
10. The complaints average is 3.5. What happens to venue 31 if you round it? (picture: exact-test)

## Traps

- **Comparing with one average for the whole table.** Kinds with small numbers never pass, and kinds with large numbers pass too easily. Ask: "Which kinds went into the average you are comparing with?" Let them run `overall-average-skew`, then `three-venues`.
- **Counting a level row as above.** The query uses greater-or-equal, so a count equal to its kind's average passes. Ask: "Is a count equal to the average strictly above it?" Let them run `all-equal-values`.
- **Stopping at one kind.** The query returns every venue with a row above average. Ask: "How many kinds does a venue need?" Let them run `one-kind-only`.
- **Rounding the average.** Rounded up, it can reach a count that was really above it. Ask: "Is 3 above 2.5, and is it above 2.5 rounded?" Let them run `fractional-average`.

## Prerequisites

- Grouping rows, and taking an average and a count for each group.
- Reading a query's result as a table for another query.
- Joining two tables on a column they share.
- The difference between a condition on rows and a condition on groups.

## Pattern

A percentage for each group, where a member counts once however many rows they have, and the whole comes from another table: a distinct count for each key, over a single total, divided as a decimal.

## Key insight

Pick the two counts before writing the query. The top is the number of different bakers in the contest, not its entry rows. The bottom is every row of the bakers table, since a baker who never entered has no row in contest_entries. Then divide with a decimal, so the fraction is still there when it is rounded.

## Questions that lead there

1. Three bakers and five entries: which entries are Ada's, and which baker has none? (picture: meet)
2. We want one row for each contest. How do you bring the entries of one contest together? (picture: entrants)
3. Contest 20 has three entries. How many different bakers entered it, and which of the two numbers does the task ask for? (picture: entrants)
4. The bottom of the division is all the bakers. If you count the bakers you can see in contest_entries, who is missing? (picture: whole)
5. What does that do to contest 20's percentage, and where would you count the bakers instead? (picture: whole)
6. Contest 20 has two of the three bakers. What does SQLite give for two hundred divided by three, when both are whole numbers? (picture: fraction)
7. Rounding comes after the division. Can it bring the fraction back, and what would you change so the fraction survives? (picture: fraction)
8. Contests 10 and 30 have the same percentage. What does the order need besides the percentage, and in which direction? (picture: order)
9. Read the finished rows aloud. Which contest leads, and why does contest 10 come before contest 30? (picture: order)

## Traps

- **Counting entry rows.** The query counts rows, so a baker with several entries in a contest counts several times. Ask: "Ada has three rows for contest 8. How many entrants is that?" Let them run `duplicate-registration`.
- **Taking the total from the entries.** The query divides by the bakers who appear in contest_entries, so a baker with no entries is left out. Ask: "Cy never entered anything. Is Cy one of all the bakers?" Let them run `never-registered`.
- **Whole-number division.** The query divides two whole numbers, and the fraction is gone before the rounding. Ask: "What should one baker out of three show, to two decimals?" Let them run `rounding-third`.
- **Ties the wrong way round.** The query sorts both columns from high to low. Ask: "Contests 3 and 7 both reach half the bakers. Which one does the task put first?" Let them run `tied-percentage`.

## Prerequisites

- Grouping rows and counting within each group.
- Counting the different values in a group, and how that differs from counting its rows.
- A scalar subquery: a query in brackets that gives one value.
- Whole-number and decimal division, and rounding to two places.
- Sorting by two columns, each with its own direction.

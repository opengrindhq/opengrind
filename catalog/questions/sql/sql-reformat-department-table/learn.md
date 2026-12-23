## Pattern

A pivot: turning several rows per group into one row, with a column for each value and the empty cells left empty.

## Key insight

A CASE for each month puts a row's revenue in that month's column and NULL in the others. Grouping by department folds the rows into one, and MAX keeps the one figure in each column because it skips NULL. A month with no row has only NULLs, so its cell stays NULL.

## Questions that lead there

1. Bulbs has one row in the table and Plants has two. How many rows should each have in the answer, and what goes in the January cell for Bulbs? (picture: rows-to-columns)
2. We want a jan column. What should a January row put in it, what should a March row put in it, and how does a `CASE` say that? (picture: spread)
3. With a `CASE` for each month, every figure is under its own month. What is still wrong with the rows? (picture: spread)
4. We group by department and leave each `CASE` as it is. How many figures did Plants have, and how many are left? (picture: fold)
5. In the jan column of the Plants group there is one figure and one NULL. Which function reads both and gives back the figure? (picture: fold)
6. What would a zero in the January cell for Bulbs say, and does the table say it? (picture: empty-month)
7. Ferns has one figure, for December. If we filter December out before grouping, what is left of Ferns? (picture: no-filter)
8. Read the final rows aloud. Is every department there once, and are all twelve months there? (picture: whole-year)

## Traps

- **No aggregate around the CASE.** The query groups by department but leaves each `CASE` bare, so a department keeps the figure of only one of its rows. Ask: "Plants has two figures in the table. How many are in your answer?" Let them run `one-month-only`.
- **Filling the gaps with zero.** Someone writes zero where a month has no row. Ask: "Is taking nothing the same as having no figure?" Let them run `gaps-in-year`.
- **Dropping the departments with one figure.** Someone keeps only departments with several rows. Ask: "Bulbs has one figure in the table. Does it come back?" Let them run `one-month-only`.
- **Cutting off December.** Someone filters the months so that they stop at November. Ask: "Which months do the twelve columns cover?" Let them run `full-year`.

## Prerequisites

- Grouping rows with GROUP BY, and getting one value from each group.
- Choosing a value by a condition with CASE.
- NULL: it means no value, it is not zero, and MAX and SUM skip it.

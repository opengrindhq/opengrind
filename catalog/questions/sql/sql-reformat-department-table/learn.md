## Pattern

Turning several rows per group into one row with a column for each value, and keeping the empty cells empty.

## Key insight

Each cell of the answer comes from one row of the table, and a department's row is built from many rows. A month with no row has nothing to put in its cell, so that cell stays empty. Empty means NULL, not zero.

## Questions that lead there

1. In the example, how many rows of the table belong to Plants? How many rows will the answer give for Plants?
2. Pottery has three rows. Which of the twelve months are in them, and which are not?
3. What should the January cell for Pottery show, given the table has no January row for it?
4. If a department has a figure for March, how many rows of the table produce its March cell?
5. Suppose you wrote a zero where a month has no row. Would that claim anything the table does not say?
6. Think of one department as a group of rows. How would you read one cell of its answer from that group?
7. Does the december column need any row from the table? What happens to it when the table has none?

## Traps

- **Filling the gaps with zero.** Someone writes zero where a month has no row. Ask: is zero the same as having no figure at all? Let them run `gaps-in-year`.
- **Dropping the departments with one figure.** Someone keeps only departments with several rows. Ask: does Bulbs have a figure in the table, and does it come back? Let them run `one-month-only`.
- **Cutting off December.** Someone filters the months so that they stop at November. Ask: which months are the twelve columns meant to cover? Let them run `full-year`.

## Prerequisites

- Grouping rows with GROUP BY and reading one value per group.
- Filtering rows with WHERE and a comparison.
- Knowing that a missing figure is NULL, and that NULL is not zero.

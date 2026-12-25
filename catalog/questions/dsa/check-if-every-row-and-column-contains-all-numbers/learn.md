## Pattern

Keep a set for each row and each column, and ask it about every number before adding it.

## Key insight

A row has n cells, and every value is between 1 and n. If nothing repeats, the row holds n different numbers, which is all of them. If something repeats, one number must be missing. So checking for a repeat answers the question, and it takes one read of the row. Columns work the same way.

## Questions that lead there

1. Show `question`. A row or column is complete when it holds every number from 1 to n. Which rows are complete? Which columns are?
2. How would you check one row with no cleverness at all? How many times might you read each cell?
3. A row has three cells, and each holds 1, 2 or 3. If no number repeats, what must the row hold?
4. If one number appears twice in that row, can all three numbers still be there?
5. So what is the only thing to look for while reading a row? What do you need to remember?
6. How can one loop read row `i` and column `i` together? Which two cells does it read at step `j`?
7. Show `seen`, then step through it. Why do both sets start empty again for row 1 and column 1?
8. In the last step, why is the answer already known, with row 2 not checked?
9. Show `complete`, then step through it. Why can't the check answer true after the first row and column?
10. Someone adds up each row and column instead. Show `totals`, then step through it. Which numbers are never found?

## Traps

- **Comparing totals.** Ask for two different rows of four numbers that both add to 10. Let them run `sums-match-values-wrong`.
- **Checking only the rows.** Ask what the columns look like when every row is the same. Let them run `col-duplicates-trap`.
- **Checking a diagonal too.** Ask what the statement says must hold every number. Let them run `repeated-diagonal-trap`.
- **One set for both the row and the column.** Say the row's number is added to it, and then the column's is looked up. Ask which cell row 0 and column 0 have in common. Let them run `single-element-valid`.

## Prerequisites

- Nested loops over a grid, with `matrix[row][column]`.
- A set, and what one lookup costs.

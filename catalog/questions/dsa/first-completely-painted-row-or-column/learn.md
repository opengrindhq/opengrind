## Pattern

Keep one count for each line of a grid, a line being a row or a column. Update two counts for each cell painted, and stop at the first count to reach 0.

## Key insight

A line is full when it has no unpainted cell left. To know that, you need how many are left, not which ones. Each paint lowers the count of one row and one column, so there is nothing else to check.

## Questions that lead there

1. Show `question`. Which cell is painted first, and which second?
2. The list gives a value. How do you find its cell without searching the whole grid each time? Show `places` and step through it.
3. After one paint, which lines could have just become full? Why no others?
4. How would you check those lines with no cleverness at all? Show `scan`, then step through it.
5. Column 1 is checked three times in that picture. What does each check learn that the one before it could have remembered?
6. Do you need to know which cells of a line are unpainted, or would less do?
7. What should a row's count start at? What should a column's start at? Show `count` and step through it.
8. Why can a count never reach 0 too early or too late?
9. What goes wrong if a column starts at the row's length? Show `wrong-count` and step through it.

## Traps

- **Watching only the rows.** Ask: "Can a whole column be painted before any row is?" Let them run `trap-column-first`.
- **Starting a column at the row's length.** Ask: "How many cells does one column have in a tall grid?" Let them run `trap-column-target`.

## Prerequisites

- Walking a grid by row and column number from 0.
- A hash map from a value to where it sits.

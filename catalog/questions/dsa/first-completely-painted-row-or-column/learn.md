## Pattern

Keep a running count for each line of a grid, and watch for the first count that finishes.

## Key insight

A row or column is full exactly when none of its cells is still unpainted. Each paint touches just one row and one column, so two counters are enough to know when a line finishes. There is no need to look at the rest of the grid.

## Questions that lead there

1. If you repaint the whole grid after each step, how much work is that per step?
2. After one paint, which lines could have just become full?
3. How many cells does a row have? How many does a column have?
4. What happens to a line's count when one of its cells is painted?
5. Where do you learn each value's cell, and can you do that once instead of each time?

## Traps

- **Checking rows only.** Ask whether a whole column can fill first. Let them run `trap-column-first`.
- **Giving every column the row length.** Ask how many cells one column has in a tall grid. Let them run `trap-column-target`.

## Prerequisites

- Two dimensional arrays and how rows and columns index them.
- Maps from a value to a position.

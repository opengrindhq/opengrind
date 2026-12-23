## Pattern

Binary search over positions. A grid whose rows follow one another in order is one sorted list.

## Key insight

Lay the rows end to end and the values never go down. So one look at the middle rules out half of the cells left, and a division turns a position back into its row and column.

## Questions that lead there

1. Show `question`. What do the two rules tell you about the numbers in the grid?
2. How would you find the target with no cleverness at all? Show `scan`, then step through it.
3. How many cells does one look rule out? How many looks is that when the target is missing?
4. What do you get if you lay the rows end to end? Show `one-list` up to the rows end to end.
5. Is that list sorted where two rows meet? Which rule says so? Now show the joins.
6. Each row has 3 cells. Which row and column is position 7? Now show the position and its cell.
7. Look at the middle of the list. If it is too small, which cells can you forget? Show `halve`, then step through it.
8. How does the search know that the target is missing? Show `missing`, then step through it.
9. How many looks does a grid of 100 by 100 need?

## Traps

- **Looking only at row starts.** Ask where in a row the target can sit. Let them run `middle-of-row`.
- **Skipping a row's last value.** Ask what the comparison does when the target equals the end of a row. Let them run `trap-row-end`.
- **Dividing by the number of rows.** Ask how many cells one row fills. Let them run `one-column-hit`.
- **Starting the high end one past the last cell.** Ask for the position of the last cell. Let them run `above-all`.

## Prerequisites

- Binary search over a sorted list.
- Whole-number division and its remainder.

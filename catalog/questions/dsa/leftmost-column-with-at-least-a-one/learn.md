## Pattern

A staircase search. The rows are sorted, so a walk that starts at the top right can drop a whole row or a whole column with each read.

## Key insight

At the top right, both answers help. A one means only columns further left can win, so step left. A zero means the rest of its row is zeros, so step down. Nothing that is dropped can beat the best column.

## Questions that lead there

1. Show `question`. Which column is the answer here? How did you find it, and could your code do the same?
2. There can be 10,000 cells and you may read 1000. What does one zero tell you about its row? What does a one tell you?
3. How would you find the first one in a single row with few reads?
4. One row has its first one in column 4. Which cells of the next row still matter?
5. Show `search-rows`, then step through it. Before each step, ask which cell is read next and which cells it settles.
6. How many reads can that take for 100 rows and 100 columns?
7. Each row starts its search afresh. Suppose you read the last cell of the top row and it is one. Which cells can you forget? What if it is zero?
8. Show `walk`, then step through it. Before each step, ask whether the walk goes left or down, and why.
9. How many times can the walk go left? How many times can it go down?
10. What should the best column be before the first read?

## Traps

- **Looking only at the top row.** Ask: "Can a lower row have a one when the top row has none?" Let them run `zero-row-above`.
- **Stopping at the first one found.** Ask: "Could a column further left have a one too?" Let them run `staircase-tail`.
- **Letting a row that finds nothing reset the best.** Ask: "What does the last row do to your answer?" Let them run `staircase-tail`.
- **Returning a column when the grid has no ones.** Ask: "What does your code return if it never sees a one?" Let them run `all-zeros-wide`.
- **Reading every cell.** Ask how many calls that makes on the largest grid. Let them run `all-zeros-large`.

## Prerequisites

- Binary search in a sorted list.
- Rows and columns of a grid, numbered from 0.

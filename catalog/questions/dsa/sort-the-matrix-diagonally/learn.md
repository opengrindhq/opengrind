## Pattern

Group the cells by a number that stays the same along each diagonal, sort each group, and write the values back.

## Key insight

A step down and to the right adds 1 to the row and 1 to the column. So `r - c` is the same for every cell of one diagonal, and different for any other. It tells each cell which list to join, and later which list to take from.

## Questions that lead there

1. Show `question`. Which cells must be sorted together? Can a value ever leave its diagonal?
2. Could you do it with swaps between a cell and the one down and to the right of it? How many passes might that take?
3. If you already had one diagonal as a list, what would be left to do?
4. Take one step down a diagonal. What happens to the row, and to the column?
5. So what can you work out from the row and the column that doesn't change? Can two different diagonals share it?
6. Show `collect`, then step through it. Before each step, ask which list the cell joins.
7. Show `order-lists`. Why put the smallest value last?
8. Show `hand-out`, then step through it. How does a cell find its list again? Why does the upper cell of a diagonal always get the smaller value?
9. What would adding the row and the column group instead? Show `wrong-way`.
10. How long can one diagonal be? What does sorting all of them cost?

## Traps

- **Adding instead of subtracting.** The sum of row and column groups the diagonals that run down and to the left. Let them run `anti-diagonal-trap`.
- **Handing the values back in the wrong order.** Lists sorted smallest first, but read from the end, give each diagonal from largest to smallest. Let them run `descending-trap`.
- **Treating the grid as square.** A loop that uses the row count for the columns misses the last columns of a wide grid, and runs off the side of a tall one. Let them run `large-rect-wide` and `typical-tall`.
- **Starting only from the first row.** When walking the diagonals one by one, those that start lower in the first column get missed. Let them run `anti-diagonal-trap`.

## Prerequisites

- Going through a grid by row and column.
- A hash map from a key to a list.
- Sorting a list in either direction.

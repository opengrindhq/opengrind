## Turn when blocked

Start at the top left, facing right. Write the next number in the current cell, then step forward. Before stepping, check the cell ahead. If it is off the grid or already filled, turn right first.

Every cell is written once, and each step is constant work, so the walk takes O(n²) time. The grid itself takes O(n²) space. With n at most 20, that is at most 400 cells, so this is fast enough. It needs a careful check at each turn, though, so the next approach is easier to get right.

## Fill one side at a time

Keep four limits for the part that is still empty: `top`, `bottom`, `left` and `right`. Fill the top row from `left` to `right`, then move `top` down one row. Fill the right column from `top` to `bottom`, then move `right` in one column. Fill the bottom row from `right` back to `left`, then move `bottom` up. Fill the left column from `bottom` up to `top`, then move `left` in. Repeat while the limits have not crossed.

Each side starts on a cell the previous side did not use, so no cell is written twice. Each cell is written once, which gives O(n²) time and O(n²) space for the grid.

Take the first example, `n = 4`. The top row takes 1 to 4, and `top` becomes 1. The right column, rows 1 to 3, takes 5, 6 and 7. The bottom row, from the right, takes 8, 9 and 10. The left column, rows 2 and 1, takes 11 and 12. The next ring has limits 1 and 2 for rows and columns, so it takes 13 and 14 across, 15 down, and 16 along the bottom of that small ring.

## Rescan the row, column and box for each cell

Go through the board cell by cell. Skip empty cells. For a filled cell, count how many times its digit appears in its row, in its column, and in its 3 by 3 box. A count above one means a repeat, so the board is invalid. If no cell fails, the board is valid.

The box is found from the cell's row and column: its top row is three times the row's band, and its left column is three times the column's band. This is simple, and the board is only 81 cells, so the cost is a small constant. It is still work that the next approach avoids.

## Keep seen digits for each row, column and box

Walk the board once, and keep three lists of sets, one for the rows, one for the columns, and one for the boxes. Each filled cell has a box number, `(row // 3) * 3 + column // 3`. Before adding the digit, check its row set, column set and box set. If the digit is in any of them, the board is invalid. Otherwise add the digit to all three.

Take the third example: a 5 at row 0, column 0 and another 5 at row 1, column 2. The first 5 has box number 0. It is in no set yet, so it goes into row 0's set, column 0's set and box 0's set. The second 5 also has box number 0 (row 1 gives 0, column 2 gives 0). Its row set and column set are empty, but box 0's set already holds a 5, so the board is invalid.

The sets never hold more than nine digits each, and there are 81 cells, so the work is constant. On a board of any size with n cells this would be O(n) time and space.

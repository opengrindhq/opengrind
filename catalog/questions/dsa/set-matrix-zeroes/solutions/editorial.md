## Mark rows and columns in sets

Start by finding the zeros, without changing anything yet. Put the row number of every zero in one set and its column number in another. Then go over the grid once more: any cell whose row is in the first set, or whose column is in the second, becomes zero.

Reading the zeros first matters. If you cleared cells while still looking for zeros, a cell you had just cleared could look like a new zero and clear more rows than it should.

This takes O(m × n) time and O(m + n) space for the two sets.

## Use the first row and column as markers

The sets can be replaced by space already in the grid. Use the first column to mark which rows need clearing, and the first row to mark which columns need clearing. Before doing that, note whether the first row and first column held zeros, because those two lines are about to be overwritten.

Take the example `[[2, 4, 6], [8, 0, 3], [5, 7, 9], [1, 2, 4]]`. The zero is at row 1, column 1. Mark it: set `matrix[1][0]` and `matrix[0][1]` to zero. Now clear every inner cell whose row marker or column marker is zero, which clears the rest of row 1 and of column 1. Neither the first row nor the first column held a zero at the start, so they are not cleared as whole lines. Their marker zeros are already the cells that had to become zero. The answer is `[[2, 0, 6], [0, 0, 0], [5, 0, 9], [1, 0, 4]]`.

This takes O(m × n) time and O(1) extra space.

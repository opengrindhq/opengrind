## Scan the touched row and column after each paint

Paint the cell for each value in `arr`. After each paint, check the row and the column of that cell by looking at every cell in them. The first full line gives the answer.

This is correct, because only the line through the new cell can have just become full. The cost is a scan of up to `m + n` cells on every step: O(m * n * (m + n)) time and O(m * n) space. It is simple, but every step can scan a long row or column.

## Count unpainted cells per line

Give every row a count of `n` unpainted cells, and every column a count of `m`. For each value in order, look up its row and column, then take one off each count. The first count to reach zero is the answer.

A line is full exactly when its count is zero, and every paint lowers exactly two counts, so each step is constant work. Finding each value's cell is done once, up front, by a pass over the grid.

Walk through the first example, `arr = [4, 1, 5, 2, 6, 3]` on a grid with rows `[1, 2, 3]` and `[4, 5, 6]`. The counts start at `[3, 3]` for the rows and `[2, 2, 2]` for the columns.

| Step | Value | Row counts | Column counts | Full? |
|---|---|---|---|---|
| 0 | 4 (row 1, column 0) | `[3, 2]` | `[1, 2, 2]` | no |
| 1 | 1 (row 0, column 0) | `[2, 2]` | `[0, 2, 2]` | yes, column 0 |

The answer is 1.

The optimal approach runs in O(m * n) time and O(m * n) space for the map of cell positions and the two count lists.

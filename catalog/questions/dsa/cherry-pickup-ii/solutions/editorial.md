## Try every walk

Each robot picks one of up to three columns on every row. A recursive search tries every combination of moves for both robots from the top row down, adds the cherries of the cells they stand in, and keeps the best total. A shared cell is counted once. The search is correct, but each row gives up to nine combined moves, so the number of walks grows like 9 to the power of the number of rows. That is O(9^rows) time and O(rows) space. It is only usable on tiny fields.

## Track the two columns, row by row

The state after any row is just the pair of columns the robots stand in. The cherries they picked earlier are already in the total, and future moves do not depend on how they got there. So keep `best[a][b]`: the most cherries collected with the robots in columns `a` and `b` on the current row, or nothing if no walk reaches that pair.

Start with the top row: `best[0][cols - 1] = grid[0][0] + grid[0][cols - 1]`. For each next row, the new state `(a, b)` comes from the nine pairs `(a', b')` where each column differs by at most one. Take the best of those, then add this row's cherries: both cells when `a != b`, and one cell when they are the same. Drop states nobody can reach. After the last row, the answer is the best state.

On `[[1, 2, 3], [4, 5, 6]]`, the top row gives `best[0][2] = 1 + 3 = 4`. On the second row, the pair `(1, 2)` comes from `(0, 2)` and adds `5 + 6 = 11`, for 15. The pair `(0, 1)` comes from `(0, 2)` and adds `4 + 5 = 9`, for 13. The pair `(1, 1)` shares a cell, so it adds only 5, for 9. The best state is 15.

The cost is O(rows × cols²) time, since each row fills cols² states with nine neighbours each, and O(cols²) space for two rows of the table.

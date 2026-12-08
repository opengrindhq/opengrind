## Row by row, undoing the last choice

Every solution has exactly one queen in each row, so place the queens one row at a time, from the top. In a row, try each column in turn. A column is safe if no queen already placed shares its column, its diagonal running down to the right, or its diagonal running down to the left.

Keep those three things in sets as the search goes. A queen in column `c` at row `r` takes column `c`, the diagonal with value `r + c`, and the diagonal with value `r - c`. Checking a square is then a set lookup, and placing or removing a queen is one add or one remove.

If a row has no safe column, the search returns to the row above. That queen gives up its square and tries its next column. When the search reaches the bottom row with every queen placed, that board counts as one solution.

Take `n = 6`. Starting with a queen in column 0 of the top row leads nowhere: every branch from there runs out of safe squares before the sixth row. So the search backs up and tries column 1, which leads to the solution with queens in columns 1, 3, 5, 0, 2 and 4 from top to bottom. The search goes on through the other three solutions and reports 4.

Cost: in the worst case the search visits every partial board, which is O(n!) in time. For `n` up to 9 the pruning keeps it small. The sets hold at most one entry per row, so the space is O(n).

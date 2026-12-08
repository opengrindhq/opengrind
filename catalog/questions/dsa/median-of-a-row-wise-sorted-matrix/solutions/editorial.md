## Sort every cell

Put all the cells into one list, sort it, and take the middle value. Because the cell count is odd, the middle is one exact index. This is correct and easy to write. It is O(N × M log(N × M)) time and O(N × M) space. It ignores the fact that each row is already sorted, and it is the baseline to beat.

## Binary search on the value

Think of the answer as a value, not a cell. For a guessed value `x`, count the cells holding a value at most `x`. The median is the smallest `x` whose count reaches half the cells, rounded up. The count only grows as `x` grows, so the guesses can be searched.

Each row is sorted, so its count takes one search: find where `x` would fit in the row, and the number of cells before that point is the row's count. Add the counts over the rows. If the total reaches the needed number, the guess is high enough, so try a smaller one. Otherwise, try a bigger one. Start the range at the smallest first cell and the largest last cell.

Walk through example 1. The rows are 1, 3, 5; 2, 4, 6; and 3, 7, 9. There are 9 cells, so 5 are needed. The range is 1 to 9. The guess 5 has 6 cells at most it, so the high end drops to 5. The guess 3 has 4, too few, so the low end rises to 4. The guess 4 has 5, enough, so the high end drops to 4. The range is now just 4. Return 4.

Time is O(N × log M × log(max value)): one search per row, for each of about 30 guesses. Space is O(1).

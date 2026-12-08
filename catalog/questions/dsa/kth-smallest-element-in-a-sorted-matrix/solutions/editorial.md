## Copy every cell and sort

Put all n × n cells into one list, sort it, and read the entry at position k, counting from one. This is correct. It takes O(n^2 log n) time, and the list holds every cell, so the extra space is O(n^2). The memory limit rules this out.

## Merge the rows with a heap

Each row is already sorted, so the smallest cell not yet taken is always the first unused cell of some row. Put the first cell of every row in a min-heap. Pop the smallest, then push the cell to its right in the same row. After k pops, the last value popped is the answer. The heap holds at most n cells, so the space is O(n). The time is O(n + k log n), which does more work than the value search when k is large.

## Search over the values

The answer is a value in the grid. Start the search at the smallest cell, which is the top-left, and end at the largest, which is the bottom-right. For a guess x, count the cells at or below x. Start at the top-right corner of the grid. In each row, move left while the cell is bigger than x, then add the number of cells left in the row. Because each column is sorted, the column position never has to move right, so one walk counts them all in O(n) time. If the count is at least k, the answer is x or smaller. Otherwise it is larger. The search makes about log(max - min) guesses, so the time is O(n log(max - min)) and the extra space is O(1).

Take the grid 2, 4 over 6, 8 with k equal to 3. The search starts at 2 and 8, and tries 5. Only 2 and 4 are at or below 5, so the count is 2, too few. It tries 7. Now 2, 4 and 6 count, so the count is 3, enough. The search narrows to 6, and 6 is the answer.

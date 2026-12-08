## Swap across the diagonal, then mirror each row

A quarter turn is two simpler moves. First swap every cell with its mirror image across the main diagonal: the cell in row `r`, column `c` trades places with the cell in row `c`, column `r`. Then reverse each row. Each step is one pass over the cells, so the work is O(n²) time and O(1) extra space.

The first pass must only swap pairs above the diagonal. Swapping every pair would undo the swap, because each pair would be exchanged twice.

## Turn each ring of four cells

Look at the outer edge. Its cells move in groups of four: a top value goes to the right, the right value goes down, the bottom value goes left, and the left value goes up. Turn one group at a time. Save the top value, pull the left value up, pull the bottom value left, pull the right value down, then put the saved top value into the right. After the outer ring is done, move one ring inward and repeat. Stop when you reach the middle.

On the two by two grid `[[6, 1], [9, 4]]` there is one ring with one group. Save 6. The 9 moves up to the top-left corner, the 4 moves left to the bottom-left corner, the 1 moves down to the bottom-right corner, and the saved 6 moves into the top-right corner. The result is `[[9, 6], [4, 1]]`.

Each cell moves exactly once, so the time is O(n²) and the extra space is one saved value. The centre cell of an odd grid is in no group and stays where it is.

The grid is at most 20 by 20, so every approach here is fast. The ring method is still the one to know, because it does the turn in one pass.

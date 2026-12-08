## Check every rectangle

Pick a top-left corner and a bottom-right corner. Check that every cell between them is a one. If so, the rectangle's area is a candidate. Try every pair of corners and keep the largest area. The method is complete, but a 200 by 200 grid has about 400 million rectangles to check, each with many cells. The time is O(R^2 C^2 · R C) and the extra space is O(1).

## Try every span under each row

Turn each row into column heights: the number of ones stacked straight up from that row, counting the row itself. A rectangle that ends on this row has a height equal to the smallest column height across its span. For each left column, extend the right end one column at a time and keep the running minimum. Each span gives a candidate area of the minimum times the width. The time is O(R C^2) and the extra space is O(C).

## Close bars on a stack, one row at a time

Use the same column heights, and scan them left to right with a stack of column positions whose heights rise. When a column is not taller than the one on top, pop that one. Its rectangle cannot grow to the right past the shorter column, and its left edge is the column left under it on the stack, plus one. Measure the area and keep going. After the last column, pop what is left, using a height of zero. Each column is pushed and popped once per row, so the time is O(R C). The stack holds at most one row of columns, so the extra space is O(C).

Take the first example, whose rows are 1 1 0, 1 1 1 and 0 1 1. After its second row the heights are 2, 2, 1. Column 0 is pushed. Column 1 has height 2, so it pops column 0 (height 2, width 1, area 2) and is pushed. Column 2 has height 1, so it pops column 1: nothing is left under it, so its left edge is 0 and the width is 2, giving area 4. Column 2 is pushed. The end pass pops column 2 with width 3 and height 1, area 3. The best area for this row is 4, which is the answer for the grid.

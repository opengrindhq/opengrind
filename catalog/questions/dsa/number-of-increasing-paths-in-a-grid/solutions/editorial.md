## Walk every path

From each cell, walk every increasing path that starts there, one step at a time, and count each path as it is reached. A path only moves to a neighbour holding a bigger number, so the walk always stops. Add up the counts over all starting cells.

This is correct, but the number of paths can be enormous. In a grid where every step right or down climbs, the paths multiply with each cell. Time grows with the number of paths, not with the number of cells, so it is far too slow at the largest sizes. Space is only the longest path.

## Sort the cells, then extend the counts

Think about the bigger neighbours first. An increasing path that starts at a cell goes on into a strictly bigger neighbour, or it stops. So the number of increasing paths starting at a cell is one (the cell alone), plus the number of increasing paths starting at each bigger neighbour.

Sort all cells from the biggest value to the smallest. When a cell comes up, every bigger neighbour has already been counted, so its count is ready. Equal neighbours are not bigger, so they are left out.

On the second example, `grid = [[9], [3]]`: sorted from the biggest, the 9 comes first. Its only neighbour is smaller, so its count is 1. The 3 comes next. Its neighbour 9 is bigger, so its count is 1 + 1 = 2. The total is 1 + 2 = 3.

Sorting costs O(mn log(mn)) time, and the table of counts takes O(mn) space. Each cell does constant work once it is reached.

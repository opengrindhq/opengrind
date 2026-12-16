## Scan, and flood each island once

Counting land cells is not enough. A three-cell island would count as three. So count islands, one for each first cell.

Walk the cells row by row. When you reach land you have not marked, that cell is the first cell of a new island. Count it. Then explore every land cell you can reach from it, moving up, down, left or right, and mark each one as you reach it.

The picture below walks the first example, one cell per step. The count goes up only where the scan finds land nobody has marked.

<figure data-figure="scan"></figure>

Most cells are water, or land already marked, so the scan skips them. Mark a cell when you push it onto the stack, not when you pop it. Then no cell waits on the stack twice.

Exploring an island uses a stack, not recursion. A large island can hold tens of thousands of cells, and a recursive call for each one could run out of room.

The second picture floods the first island of the first example. Each pass takes one cell off the stack and pushes the land beside it.

<figure data-figure="flood"></figure>

Each island is counted once, at its first cell, and every cell is marked once. For a map of m rows and n columns, time is O(m × n): each cell is looked at a few times. Space is O(m × n) in the worst case, for the marks and the stack.

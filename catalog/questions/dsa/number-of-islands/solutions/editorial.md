## Flood each island from its first cell

Finding land is easy. The hard part is knowing whether it belongs to an island you already counted.

A tempting shortcut checks only two neighbours. It counts a land cell when neither the cell above nor the cell to its left is land. Every island has a cell like that, so it sounds right.

The picture below shows the second example, a plus shape. Step through it to see the two cells the shortcut counts, then the cell that joins them.

<figure data-figure="shortcut"></figure>

It counts the top cell, then the left end of the middle row as another island. Both belong to one island, which only shows at the middle cell. Looking at two neighbours is not enough. To know whether cells share an island, we have to follow the land itself.

So count an island the first time you touch it, then mark all of it. Scan the cells row by row. Skip water and marked land. Unmarked land is a new island: add one to the count, then mark every cell joined to it.

The picture below runs this on the first example, one scanned cell at a time. Each island gets its own tint, and water is crossed off as the scan passes. Watch the two cells at the top left get marked together. When the scan reaches the second of them, the count stays put. At the end every cell is crossed off or marked, so nothing was missed.

<figure data-figure="scan"></figure>

To mark a whole island, keep a stack of cells still to visit. Take one cell off. Look at the cells above, below, left and right of it. Any unmarked land there joins the island: mark it, and put it on the stack. The code calls these cells `joined`. When the stack is empty, the island is done.

The picture below follows the stack on the plus shape, one cell taken off at each step. Rows and columns count from zero.

Watch the second step: the middle cell comes off, and the three cells round it are marked and go on. The next cells find nothing new, so the stack runs down. When it is empty, all five land cells are marked and the count is still one. The left end that fooled the shortcut is marked too, so the scan skips it.

<figure data-figure="spread"></figure>

Mark a cell when you put it on the stack, not when you take it off. Otherwise two neighbours can both add the same cell. A stack also replaces recursion here. A large island has tens of thousands of cells, and one recursive call per cell can overflow.

This is correct because every island has one cell that the scan reaches first. Nothing has marked it yet, so it adds one to the count. The spread then marks the rest of that island, so none of those cells adds again.

One near-miss breaks it: also stepping diagonally. Cells that touch only at a corner are separate islands. The picture below shows the first example again, with each island in its own tint.

<figure data-figure="diagonal"></figure>

Each island meets the next at a corner only. A version that steps diagonally joins all the land here into one island. The answer is three.

For an m × n map, time is O(m × n). The scan visits each cell once. Each land cell goes on the stack once and checks four neighbours.

Space is O(m × n) in the worst case. On a map that is all land, the marks hold every cell.

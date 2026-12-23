## Walk each island with a stack

Finding land is easy. The hard part is knowing how far an island goes: one cell sees only its own four sides.

So follow the land. Start at a land cell and visit every land cell you can reach by stepping up, down, left or right. The number of cells visited is that island's area.

The simplest version does this from every land cell. It gives the right answer, but an island of 2,500 cells is then walked 2,500 times. Every one of those walks counts the same cells and finds the same area.

One walk from any of its cells is enough. So mark the whole island as seen during that walk, and never start from a marked cell. Then scan the grid, and keep the largest area.

The picture below runs this on the last example. Watch the table called `seen`. Unseen land starts an island, and the whole island turns true at once. When the scan reaches the rest of its cells, it skips them.

<figure data-figure="scan"></figure>

The first island has 2 cells, the next has 4, and the last has 1. The largest is neither the first nor the last, so every area has to be compared.

### Count one island

Visiting an island this way is often called a flood fill. It needs a list of cells still to visit. We use a stack, a list where the last cell added is the first taken off.

Take a cell off and add one to the area. Any unseen land on its four sides joins the island: mark it, and put it on the stack. When the stack is empty, the island is done.

The picture below follows the stack through each island in turn. Watch the block of four. Its cells form a loop, so its third cell off the stack has land on two sides, and both are seen already. Nothing is added twice.

<figure data-figure="walk"></figure>

Mark a cell when it goes on the stack, not when it comes off. In that block, the bottom left cell waits on the stack while another neighbour looks at it. Without its mark, it would go on again and be counted twice.

### Why it's correct

Every island has one cell that the scan reaches first. Nothing has marked it yet, so a walk starts there. The walk reaches every cell joined to it and nothing else, so its count is the island's area. All those cells are now marked, so the island is measured exactly once.

The near-miss is to step across corners as well. The picture below tries that on three land cells in a diagonal.

<figure data-figure="corner-steps"></figure>

It reports 3, but the answer is 1. Cells that touch only at a corner are separate islands.

### Cost

For `m` rows and `n` columns, time is O(m·n). The scan reads each cell once. Each land cell goes on the stack once and checks four sides.

Space is O(m·n). The `seen` table has an entry for every cell, and the stack can also grow with the size of an island.

A recursive walk is shorter to write. But on a 50 by 50 grid of land it can go 2,500 calls deep, which is more than some languages allow by default. The stack avoids that.

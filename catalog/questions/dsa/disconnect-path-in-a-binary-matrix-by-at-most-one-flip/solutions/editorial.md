## Flip each cell in turn

One flip is allowed, but we don't know which cell matters. Many routes may cross the grid, and the flip has to stop all of them at once.

The plain way is to try every cell. First check that a route exists at all. If none does, the answer is already `true`. Otherwise flip one cell, search again from the start, and undo the flip. If the search can't get to the finish, that flip works.

The picture below walks the first example. Watch the finish, the bottom-right cell of the right grid. The answer is found when it says false.

<figure data-figure="every-flip"></figure>

This is correct, because it tries every flip the rules allow. But each flip costs a search of the whole grid. With 100,000 cells, that is up to 100,000 searches of 100,000 cells: O((m n)²) time. Each search keeps one answer per cell, so the space is O(m n).

Opening a `0` never helps either, since it can only add routes. We want the one cell that every route uses.

## Mark the cells on a route, then look for a lone one

A flip only matters if the cell is on a route. So first find those cells.

A cell is on a route when two things hold. The start can get to it, and it can get to the finish. Join the two halves and you have a whole route through the cell.

### From the start

A route enters a cell from above or from the left. So fill a grid row by row, and each cell only needs those two answers.

<figure data-figure="from-the-start"></figure>

If the finish says false here, no route exists, and the answer is `true` with no flip.

### And to the finish

Now do the same backwards. A route leaves a cell down or to the right, so fill from the bottom-right corner. Watch for the two orange cells. Each holds `1`, and each is useless: one can't be reached, and the other is a dead end.

<figure data-figure="both-ways"></figure>

### Count the route cells on each diagonal

Every move goes right or down, so it adds 1 to row + column. After `d` moves, every route stands on a cell where row + column is `d`. Those cells form a diagonal. A route uses exactly one cell of each diagonal.

So if a diagonal has only one route cell, every route goes through it. The picture below counts them, skipping the two corners, which can't be flipped.

<figure data-figure="one-per-diagonal"></figure>

### Why it's correct

If a diagonal has one route cell, flipping it cuts every route. If it has two or more, flipping one leaves a route through another. That route uses only one cell of this diagonal, so it never touched the flipped cell.

So when every diagonal between the corners has at least two route cells, no flip is enough. That is the second example: its two inner diagonals hold two route cells each, and the answer is `false`.

Count route cells, not every `1`. In the picture's grid, every diagonal between the corners holds two 1s. Counting those returns `false`, but the answer is `true`.

### Cost

Each pass visits every cell once and does constant work there, so the time is O(m n). The two grids of answers and the lists of route cells take O(m n) space.

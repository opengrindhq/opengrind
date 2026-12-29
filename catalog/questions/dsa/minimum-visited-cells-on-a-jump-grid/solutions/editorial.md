## Check every cell that could jump here

From one cell you may have thousands of places to land, and the best landing is not obvious. So turn the question around. Which cells can jump to this one?

Only cells to its left in the same row, or above it in the same column. A cell `d` places away can jump here when its number is at least `d`. Among those that can, pick the one with the fewest cells on its own path, and add one.

The picture below does this on the first example, row by row. Everything to the left and above is worked out before it is needed. Watch the grey cells: they are looked at and turn out to be no use.

<figure data-figure="look-back"></figure>

It is correct, because every last move into a cell is checked. But each cell looks back over its whole row and column. That is O(mn(m + n)) time and O(mn) space. One row of 100,000 cells takes about 5 billion looks.

## Search outward, skipping cells already reached

A shortcut is tempting: always jump to the biggest number in range. The picture below tries it on test `big-number-trap`.

<figure data-figure="biggest-first"></figure>

A big number says how far you can go next, not how close the finish is. So no single jump can be trusted, and we need to follow all of them.

### Give out the smallest numbers first

Every move adds exactly one cell. So give each cell a number, the cells on its shortest path, and work in order of those numbers.

Keep a queue, a line where cells join at the back and leave from the front. It begins with the start, numbered 1. Take the front cell off. Each cell in its range with no number yet gets the front cell's number plus one, and joins the back. This is breadth-first search.

The picture below runs it on the first example. Watch the numbers in the queue: they never go down from front to back.

<figure data-figure="outward"></figure>

Cells leave in order of their numbers. So the first cell to reach another one gives it the smallest number it can have. A later one could only match it or do worse.

### Don't look at a reached cell again

One waste is left. Jumps overlap, so the same cells come into range again and again. Take one row of 100,000 cells where each jump covers 50,000. Checking every cell in every range takes over 2 billion looks, though each cell gets a number only once.

So let each column of a row name where to look next. A column not reached yet names itself. Once reached, it names the column after it. Follow these numbers and you land on the first column not reached, past all the others. Then make every column you passed name that landing place, so the next look gets there faster.

The picture below shows this on one row. Watch the blue cells: where the look starts, and where it lands.

<figure data-figure="leap"></figure>

Each column of the grid keeps the same kind of list for its rows. A reached cell is marked in both lists, because a jump may come from the left or from above. This way of following and shortening links is called union-find.

### Traps

Count cells, not moves. The start is numbered 1, so test `single-cell` gives 1.

A jump of `v` may land exactly `v` places away. Stopping one short returns -1 on test `two-cells-open`, but the answer is 2.

Mark a reached cell in its row's list and in its column's list. With the row alone, jumps from above queue the same cells over and over. Test `square-small-steps` then runs out of time.

If the queue runs empty, no path reaches the finish, so return -1.

### Cost

Each of the `mn` cells joins the queue at most once. It makes one look right and one down, plus one more for each cell it reaches. So there are at most about `3mn` looks. Shortening the links keeps a look close to constant time, so the total is close to O(mn). The strict bound adds a log factor. The lists and the queue take O(mn) space.

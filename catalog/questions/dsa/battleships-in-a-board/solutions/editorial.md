## Flood each ship from its first cell

Finding ship cells is easy. The hard part is that a long ship has many of them, and it must be counted once.

One way is to count a ship the first time you touch it, then mark all of it. Scan the board row by row. Skip water, and skip any ship cell that is already marked. An unmarked ship cell starts a new ship, so add one to the count. Then follow the ship up, down, left and right, marking every cell you reach.

This works because ships never touch side to side or top to bottom. The cells you can reach from one ship cell are exactly that ship, and nothing else.

The picture below runs this on the fourth example. The second grid holds the marks. Watch all three cells of the ship in the top row get marked at its first cell. The scan then skips the other two cells.

<figure data-figure="flood"></figure>

Following a ship this way is called a flood fill. The code keeps a stack, a pile of cells still to visit.

On a board of m rows and n columns, this takes O(m × n) time. The scan visits each cell once, and each ship cell is followed once. The second grid has one mark for every cell, so space is O(m × n) too. We store all those marks only to know whether a ship was already counted.

## Count the first cell of each ship

A ship here is always one straight line. So we don't need to follow it. We can choose one cell to stand for the whole ship, and count only that one.

Choose the cell where the ship starts: its left end if it runs across, its top if it runs down. But the scan sees one cell at a time. How does it know that a cell is a start?

Checking only the cell to the left is not enough. The picture below shows that shortcut on the third example, one ship running down.

<figure data-figure="left-only"></figure>

Every cell of that ship has nothing to its left, so the shortcut returns 3. The answer is 1. Checking only the cell above fails the same way on a ship that runs across.

So check both. A ship cell is a start when the cell above and the cell to its left are both not `X`. The picture below runs this on the fourth example, with no second grid. Watch the two cells it looks at for each `X`.

<figure data-figure="starts"></figure>

### Why each ship counts once

Take any cell of a ship except its start. The cell before it in the same ship is directly above it or directly to its left. So one of the two checks finds an `X`, and the cell is not counted.

Now take the start. An `X` above it or to its left would touch this ship, so it would have to be part of it. But the ship is straight and begins here. Both checks find no `X`, and the cell is counted.

### The edges of the board

The top row has no cell above it, and the first column has no cell to its left. Test for that before you read the neighbour.

In Python, a missing test does not crash. `board[-1]` is the last row, so a ship cell there can hide a start in the top row. On the first example that mistake returns 2, but the answer is 3.

### Cost

Each cell is visited once and looks at two neighbours at most, so the time is O(m × n). We keep only the position and the count, so the extra space is O(1). The board is never changed.

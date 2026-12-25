## Take the top row and turn the rest

Reading the list is easy. The hard part is knowing which cell comes next, because the spiral keeps turning, and each lap is smaller than the last.

So split the work in two. First list the cells in spiral order. Then give the first cell the first value, the second cell the second value, and so on.

To find the order, start with the one part that needs no turn: the top row. Take it. The spiral now goes down the right side of what is left. Turn those cells a quarter turn anticlockwise, and that right side becomes the top row. Now take a top row again.

The picture below lists the cells of the third example this way. Watch the right side of the first grid. The turn makes it the top row of the grid below.

<figure data-figure="turned-rest"></figure>

This is correct because every step takes exactly the stretch the spiral walks next, and a cell that is taken is gone.

### Cost

Each step removes one row and copies every cell that is left. There are at most `2 × min(m, n)` steps, so the time is O(m × n × min(m, n)). The copies and the order take O(m × n) space. On a grid of 316 by 316 cells that is more than 600 turns, only to learn where the walk goes.

## Fill ring by ring

We can work out the order without moving any cells. The first lap walks the edge of the grid, one ring of cells. Take that ring away, and what is left is a smaller rectangle. Its first cell is just inside the old corner, so the spiral starts there again in the same way.

Four numbers describe that rectangle: its first and last row, `top` and `bottom`, and its first and last column, `left` and `right`. We call them the limits. After each ring, all four move in by one. This is often called layer-by-layer traversal.

Each ring has four sides, walked in this order:

1. the top row, left to right;
2. the right column, from just below the top corner to the bottom;
3. the bottom row, going left from beside that corner;
4. the left column, going up, stopping just below the top row.

The picture below fills the same grid. Watch what happens after 10 is written: the limits move in, and the next ring is a single row.

<figure data-figure="ring-walk"></figure>

### Why it is correct

Every cell is in exactly one ring, and each ring lists its cells once, in walking order. So no value is written over, and no cell is skipped. The grid starts filled with `-1`, so when the list ends we can stop at once. The cells not reached already hold the right answer.

The last ring may be one row, one column or one cell. The loop must still run for it, so it goes on while `top <= bottom` and `left <= right`. With `<` in place of `<=`, the centre of a 3 by 3 grid stays `-1`, as the test `square-ramp` shows.

A single row is covered by the top side alone, and a single column by the top and right sides. The checks before the bottom and left sides stop either from being listed twice.

### The trap

It is tempting to walk cell by cell and turn only at the edge of the grid. The first three turns do happen there. The fourth doesn't. The picture below runs that code on the same example.

<figure data-figure="edge-only"></figure>

A cell-by-cell walk can work, but it must also turn when the next cell already has a value. Here `-1` can mark an empty cell, because no value in the list is negative.

### Cost

Each cell is listed once and written at most once, so the time is O(m × n). The grid takes O(m × n) space, which any answer needs. The copied values and the current ring take no more than that.

## Look at the eight places around each cell

Counting mines is easy. The slips come from two places: mines that touch only at a corner, and cells at the edge of the grid.

The plainest way is to search the whole grid for each empty cell and keep the mines that touch it. A grid of 300 × 300 has 90,000 cells, so that is about 8 billion looks. Nearly all are wasted, because a mine two cells away can't change this count.

So each cell only needs to look right around itself. A common first try looks up, down, left and right. The picture below runs that on the `diagonal-corner` test. Watch the first cell: the only mine touches it, and the code never looks there.

<figure data-figure="four-sides"></figure>

A cell and everything that touches it fit in a 3 × 3 block. That leaves eight places to look, corners included.

Two small loops visit them. `dr` is the step in rows and `dc` the step in columns, and each goes through -1, 0 and 1. When both are 0, the place is the cell itself, so the code skips it. A place off the grid is skipped too. The Python code first lists the places that are left, as `touching`. The other languages check each place as they reach it.

The picture below runs this on the fourth example. In the grid on the left, compare the blue cells for a corner, an edge and a middle cell.

<figure data-figure="eight-places"></figure>

### Why every count is right

A mine that touches the cell is in one of the eight places, so it is found. Each place is visited once, so no mine is counted twice. Anything outside those places doesn't touch the cell, so leaving it out is safe.

The check that a place is on the grid must come before the read. In Python, row -1 is not an error: it reads the last row. Without the lower check, the top left cell of the `corner-mine` test finds the mine in the opposite corner. It gets 1 instead of 0. In C++, reading outside the grid can give any value or crash.

Two details are about the output. A mine keeps its `x`, so the code copies it before any counting. And a count is written as a character, `3` as text and not as a number.

### Cost

Let the grid have `rows × cols` cells. Each one checks at most nine places, however big the grid is. So the time is O(rows × cols). For 300 × 300 that is at most 810,000 checks instead of 8 billion.

The new grid takes O(rows × cols) space. Beyond the answer itself, the code keeps only a few numbers.

## Walk with a visited grid

The spiral turns at a different place on every lap. The first lap turns at the corners of the grid. The next lap turns one cell sooner, where the first lap has already been.

So follow the statement's own rule. Keep a second grid, `seen`, with a mark for every cell taken. Stand on the top-left cell, facing right. At each step, take the cell you stand on, mark it in `seen`, and look one cell ahead. If that cell is off the grid or already marked, turn clockwise first. Then move. Stop after `rows × cols` steps, one for each cell.

The picture below runs this on a grid of 3 rows and 4 columns from the tests. Watch the left side: going up, the walk stops below the first cell, because that cell is marked, not because the grid ends there.

<figure data-figure="turn-rule"></figure>

### The trap

Turning only at the edge looks like enough, since the first lap does exactly that. The second lap breaks it. The picture below drops the `seen` check on the same grid, the test `turn-trap`. Going up the left side, it walks back into the top row and takes 2 and 4 again, and it never reaches 3 and 5.

<figure data-figure="edge-only"></figure>

### Cost

Each cell is taken once and each step does constant work, so the time is O(mn). The `seen` grid holds a mark for every cell, so the extra space is O(mn).

## Walk one layer at a time

The `seen` grid can go. Between sides, the cells not yet taken always form a rectangle, because each side of a lap strips one whole row or column off it. Four numbers describe that rectangle: its `top` and `bottom` rows and its `left` and `right` columns. We call them the limits.

Each lap walks the four sides of the rectangle, and moves one limit in after each side:

1. the top row, left to right, then `top` moves down one row;
2. the right column, top to bottom, then `right` moves left one column;
3. the bottom row, right to left, then `bottom` moves up one row;
4. the left column, bottom to top, then `left` moves right one column.

A side starts where the last one ended, inside the new limits, so no corner is taken twice. Laps go on while `top ≤ bottom` and `left ≤ right`, that is, while the rectangle still holds a cell. This is often called layer-by-layer traversal.

The picture below runs it on the same grid. A tint marks the cells the limits still fence in. Watch the card: each side ends with one limit moving. The second lap has a single row left, and the walk takes it once.

<figure data-figure="limits"></figure>

### Why the two checks

After the top side, the rectangle may have no row left. The right side is safe then: it runs over rows from `top` to `bottom`, so it finds none. The bottom side is not. It runs over columns, which are still there, along row `bottom`, which the top side has just taken. The left side has the same problem when no column is left.

So the bottom side runs only if `top ≤ bottom`, and the left side only if `left ≤ right`. The picture below drops both checks and runs on the test `single-row-trap`, a grid of one row. The top side takes all three cells, then the bottom side walks the same row back and takes 1 and 6 again.

<figure data-figure="no-recheck"></figure>

### Cost

Each cell is taken once, so the time is O(mn). Apart from the output, the walk keeps only the four limits, so the extra space is O(1).

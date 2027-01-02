## Look right and down from each cell

One cell of the wrong colour can hide anywhere in the grid, and a row that looks perfect says nothing about the row under it. So every shared side has to be checked. The only question is how to do that without missing one.

The plain way is to stand on each cell and look all four ways: up, down, left and right. If any neighbour has the same colour, the answer is false. This is correct, but it does every check twice. The cell on the left looks right, and then the cell on the right looks back.

On a valid grid of 200 by 200 there are 79,600 shared sides, so looking all four ways makes 159,200 checks.

Each shared side has a cell on its left or a cell above it. Let that cell do the check, and no cell ever needs to look back. Each cell looks right and looks down, and that is all.

The picture below walks the first example. Watch the boxes between the cells: each one fills once, and none is left white at the end. The grey gaps are corners, so they never fill.

<figure data-figure="walk"></figure>

Watch the edges too. A cell in the last column has nothing to its right, but it still looks down. A cell in the bottom row has nothing below, but it still looks right. Each look needs its own test that the cell is there.

A valid grid needs the whole walk. A bad one can stop early, because one match is enough. The second example stops at its first cell: the 0 differs from the cell to its right, but matches the 0 below.

<figure data-figure="first-match"></figure>

### Why it's correct

Take any two cells that share a side. Either one is left of the other, or one is above the other. The left or upper cell checks that side on its own turn, so no side is missed.

If a check finds a match, the grid breaks the rule, and `false` is right at once. If the walk ends with no match, every shared side has two colours, so `true` is right.

### Rows alone are not enough

It is tempting to check only that each row alternates. The picture below runs that idea on two equal rows, `1, 0, 1` above `1, 0, 1`.

<figure data-figure="rows-only"></figure>

Each row is fine by itself, yet every column holds the same colour twice. Looking down as well finds this at the very first cell.

### Cost

Each cell makes at most two checks, so the time is O(rows × columns). Looking all four ways has the same growth. We save half the checks, and the code has two edge tests to get right, not four. Only the position is stored, so the extra space is O(1).

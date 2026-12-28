## Check every pair of squares

Finding the largest square is not enough. A second one of the same side must fit beside it, and the largest square may leave no room.

The plainest way is to try each side, from the largest down. List every usable square of that side by its top-left cell. Then check them two at a time, and stop at the first two that share no cell.

Two squares of side `s` share no cell when their top-left cells are at least `s` rows apart, or at least `s` columns apart. The picture below runs this on the fourth example. Watch the gap between the two squares.

<figure data-figure="every-pair"></figure>

It is correct, because no pair of a bigger side is skipped. But a grid of `n · m` cells can hold about that many squares of one side, and we may compare them all with each other. We do that for each of up to `min(n, m)` sides. That is O(n² · m² · min(n, m)) time and O(n · m) space. A 300 by 300 grid is far too big for it.

## Largest squares on each side of a cut

Look again at what "apart" means. One gap is at least `s`, in rows or in columns. So one square is finished before the other begins, and a straight line fits between them.

The picture below shows why that is always so.

<figure data-figure="apart"></figure>

Squares that share neither a row nor a column can be cut either way.

So we don't need pairs at all. A grid has only `n - 1` cuts between rows and `m - 1` between columns. For each cut, take the largest square on one side and the largest on the other. A big square holds every smaller one, so the pair can have the smaller of the two sides.

### One number for each cell

We need the largest square inside each part, and fast. Say a square ends at its bottom-right cell. Give each cell the side of the largest usable square ending there.

A cell that is not usable gets 0. A usable cell gets one more than the smallest of three neighbours: up, left and diagonal. In the top row or the first column it gets 1. The picture below fills these numbers in.

<figure data-figure="ends"></figure>

Filling a table from answers already worked out is called dynamic programming.

The smallest neighbour is the right one to use. Squares of that side end at all three neighbours, and with this cell they cover a square one bigger. Anything bigger still would need a bigger square at every neighbour.

A second table does the same from the other corner: the largest square that starts at each cell, its top-left one. It is filled from the bottom-right, reading down, right and diagonal. The picture below fills one row at a step.

<figure data-figure="starts"></figure>

### Try every cut

Squares before the cut must end before it, so the first table is read there. Squares after it must start after it, so the second table is read there. The picture below tries all five cuts of the example.

<figure data-figure="cuts"></figure>

The two cuts between rows reach only 1. The cut after two columns reaches 2, and that is the answer.

The code doesn't search each part again for every cut. It keeps the largest number seen so far in `before`, going forwards, and in `after`, going backwards. The columns use the same function, on both tables turned on their side.

### The traps

Trying only cuts between rows misses squares that sit side by side. On two rows of four usable cells it returns 1, but the answer is 2.

Reading the first table on both sides is wrong too. In the example, the last column holds a 3 in that table. That square reaches back over the cut, so it doesn't fit in one column.

### The cost

Each table takes constant work per cell, and so does finding the largest number of each row and column. That is O(n · m) time. The two tables take O(n · m) space.

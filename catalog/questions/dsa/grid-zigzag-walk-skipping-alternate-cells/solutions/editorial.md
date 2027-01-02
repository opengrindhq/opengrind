## Write the walk out, then keep every other cell

The task mixes two rules. The walk turns around on every row, while the skip runs straight through and ignores the rows. Doing both at once is where mistakes creep in.

So do them one after the other. First write down every value in walking order, in a list called `walk`. A row that runs right is added as it stands. A row that runs left is added in reverse.

Now there are no rows left to think about. The 1st, 3rd and 5th cells of the walk sit at places 0, 2 and 4 of the list. Take every second place, starting from 0.

The picture below runs this on the fourth example. Three steps build the list, one row each. Then `i` jumps along it, two places at a time.

<figure data-figure="write-the-walk"></figure>

### The trap: starting again on each row

It is tempting to drop the list and treat each row on its own: turn it around if needed, then keep its first, third and fifth cells. When every row has an even number of cells, that works. Each row ends on a skipped cell, so the next one does start with a kept cell.

A row with an odd number of cells ends on a kept cell. The next row must then start with a skip. The picture below shows the shortcut going wrong on the same grid. Watch the middle row.

<figure data-figure="restart"></figure>

The smallest grid that shows it is `[[1, 2, 3], [4, 5, 6]]`. The shortcut returns `[1, 3, 6, 4]`, but the answer is `[1, 3, 5]`.

### Cost

Call the grid `m` rows by `n` columns. Every cell is written to the list once, and half are read back, so this is O(m × n) time. The list holds the whole grid again, so it takes O(m × n) extra space.

## Walk the grid with a keep/skip switch

The list remembers every value, but the skip needs very little of that. To decide about a cell, we only need to know whether the last one was kept.

One true-or-false value is enough. Call it `keep`. It starts as true. At each cell, take the value if `keep` is true, then flip `keep` either way. Set it once, before the first row, and never set it again.

The walk itself comes straight from the grid. On a row that runs right, step 0 is column 0. On a row that runs left, step 0 is the last column, so the column is `width - 1 - step`. Row numbers count from 0 in the code, so the even ones run right.

In the picture below, watch the two drops to a new row. The first lands on a skip and the second on a keep, because the switch carries on from the row above.

<figure data-figure="switch"></figure>

### Why it's correct

The switch flips once per cell, and the walk visits each cell once. So it says keep at the 1st, 3rd and 5th cells of the walk, and at every odd count after that. Where a row ends makes no difference.

The kept cells also form a chessboard pattern. Each move goes to a touching cell, one step sideways or straight down. So the row number plus the column number changes by 1 each time, from even to odd or back. The first cell is at 0 + 0, which is even, so the kept cells are exactly those where the sum is even. You could test that sum instead of holding a switch.

### Cost

Each cell is visited once, so the time is still O(m × n). Apart from the answer, only a few variables are stored, so the extra space is O(1). The largest grid here has 2,500 cells, so both versions are fast. The switch saves the copy.

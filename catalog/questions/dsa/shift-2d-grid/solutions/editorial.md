## Shift the whole grid once, k times

Most values only move one cell to the right. The hard ones are at the ends: a value at the end of a row has to leave its row, and the last value has to go back to the start.

The simplest way is to do what the question says. Make a new grid, and fill each cell from the cell just before it:

- Inside a row, that is the cell to the left.
- For the first cell of a row, it is the end of the row above.
- For the first cell of the grid, it is the last cell.

Then do it again, `k` times in all. A new grid keeps the old values safe while we still read them.

The picture below uses the fourth example, with `k = 8`. Watch the grid after shift 3 and after shift 6.

<figure data-figure="one-shift"></figure>

After 3 shifts, a row's length, the grid is not back as it was. After 6 shifts it is, because there are 6 cells and each value has passed through all of them.

### Cost

Each shift copies all `m × n` cells, so the time is O(k × m × n). The largest input has 2,500 cells and 100 shifts, which is 250,000 copies. That is fast enough here. The new grid takes O(m × n) space.

But most of the work is wasted. Each value is copied `k` times, and only its last place matters.

## Move each value to its new index in one pass

The rows make the grid look harder than it is. Read it row by row and write the values down as one line. The picture below does that. Look at 30 and 40 when it is done.

<figure data-figure="one-line"></figure>

The end of a row and the start of the next are neighbours in the line. So the special case for row ends is gone. A shift moves every value one place along the line, and only the last value goes back to the front.

Then `k` shifts move a value `k` places along the line, and we can do that in a single move. A full round of `m × n` shifts changes nothing, so first keep only the remainder: `s = k % (m × n)`.

The value at place `p` goes to `p + s`. If that is past the end, it carries on from the front. Taking the remainder by the number of cells does both: `(p + s) % (m × n)`.

The picture below runs this on the same example. Six moves do the work of eight whole shifts.

<figure data-figure="new-places"></figure>

At the end, cut the new line after every `n` values. Each piece is one row of the answer, as the small grid shows. Moving a list round like this is called rotating an array.

### Why it's correct

One shift adds 1 to a value's place, and the last place goes back to 0. After `k` shifts the place has grown by `k`, less any full rounds. That is what the remainder gives. All values move by the same amount, so no two land on the same place and none is lost.

The remainder must be by the number of cells, not by the length of a row. On `[[1, 2, 3], [4, 5, 6]]` with `k = 4`, dividing by the row length leaves 1 shift instead of 4. It returns `[[6, 1, 2], [3, 4, 5]]`, but the answer is `[[3, 4, 5], [6, 1, 2]]`. Three shifts moved each row into the other row, not back home.

### Cost

Each value is read once, moved once and copied into a row once. That is O(m × n) time, however large `k` is. The two lines take O(m × n) space.

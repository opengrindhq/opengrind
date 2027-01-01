## Add up every rectangle from scratch

There aren't many rectangles to check. Each one starts at the top-left cell, so its last cell, at the bottom right, is enough to name it. A grid of `m` rows and `n` columns has `m × n` of them. What's hard is getting each total without adding the same cells again and again.

The plain way ignores that problem. For each last cell, add up the whole rectangle and compare the total with `k`.

The picture below does this on the fourth example, where `k` is 8. Each total is written where its rectangle ends. Watch how much of the blue area was already blue one step earlier.

<figure data-figure="from-scratch"></figure>

It is correct, because every rectangle is added up and compared. But the nine rectangles took 36 additions for a grid of nine cells. The cost is O(m² × n²) time and O(1) space. A grid of 1000 by 1000 would need about 250 billion additions.

## Running totals per column, row by row

Take any rectangle and cover its last row. What's left is the rectangle that ends one row higher, and its total is already worked out.

So each total is **the total above, plus the current row up to this column**. The row part is cheap too. As we walk right, a running sum grows by one cell at a time.

We don't need to keep every old total. One box for each column is enough: `column_sums[c]` holds the total of the rectangle that ends at column `c` in the last row read. Add the running sum to the box, and it holds the total for the current row.

The picture below fills in the same nine totals. Blue is the rectangle already known. Orange is the piece of the current row that joins it. No blue cell is added again.

<figure data-figure="add-one-row"></figure>

The sum of everything from the top-left corner to a cell is called a 2D prefix sum. Here we use each one as soon as it is made, so one row of them is enough.

### Why it's correct

The blue and orange parts share no cell, and together they cover the whole rectangle. In row 0 there is no blue part, and the box starts at 0, so the sum still holds. Every cell ends exactly one rectangle, so each rectangle is compared once.

Three slips to avoid:

- **The running sum starts again at 0 on every row.** If it carries on, cells from earlier rows are added twice. On `[[2], [3], [1], [4], [5]]` with `k = 6`, that returns 1, but the answer is 3.
- **The box takes the running sum, not only the cell.** Adding only the cell gives the total of one column, not of the rectangle. On the first example that returns 4, but the answer is 3.
- **"At most `k`" includes `k`.** In a 2 by 2 grid of 2s with `k = 4`, two rectangles total exactly 4. A `<` in place of `<=` returns 1, but the answer is 3.

### Cost

Each cell costs two additions and one comparison, so the time is O(m × n). The boxes take O(n) space, one for each column. The largest total possible is 1000 × 1000 × 1000, a billion, which fits in a 32-bit integer.

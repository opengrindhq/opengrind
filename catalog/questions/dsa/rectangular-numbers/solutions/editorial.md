## Count steps to the closest side

Row by row, this grid is awkward. The top row is all the same value, the next one is not, and the middle row falls and rises again. It gets simple when you look at one cell at a time.

**The slow way first.** Stand on a cell and walk straight out to each of the four sides, counting steps. The smallest count is the closest side. Subtract it from `n` and write the result. This is right, but every cell walks the full height and the full width of the grid. For n = 100 there are 39,601 cells, and the walks take almost 16 million steps. In general that is O(n³).

**The insight.** A cell's row and column numbers already are its step counts, so there is nothing to walk. With `size = 2n - 1`, the cell at row `i` and column `j` is:

- `i` steps from the top, and `size - 1 - i` from the bottom
- `j` steps from the left, and `size - 1 - j` from the right

The picture below measures one cell of the grid for n = 3. Watch how each walk matches a count you can read off.

<figure data-figure="one-cell"></figure>

The code does this for every cell. In the next picture, each row's count to the top or bottom is already on the right, and each column's count to the left or right is in the last row. Watch the smaller one decide.

<figure data-figure="row-by-row"></figure>

**Why it is correct.** The statement defines a cell by its closest side. A square has only four sides, and we measure all four, so the smallest count is the closest side. No cell needs another cell's value, so the order of filling doesn't matter. The two loops visit each cell once.

The centre is `n - 1` steps from every side, so it holds `n - (n - 1) = 1`. For n = 1 the only cell is both edge and centre, and it holds 1.

**The trap: measuring only two sides.** It is easy to use the row number and forget the column. The picture below compares that with the right grid.

<figure data-figure="two-sides-only"></figure>

The top row looks fine, so check the middle one. The first example, n = 2, catches this too: its middle row must be 2, 1, 2, but the stripes give 1, 1, 1.

**The other trap: two-digit values.** Some build each row as text and read it back one digit at a time. That works up to n = 9, then breaks.

<figure data-figure="ten-in-one-cell"></figure>

The test `n-ten` catches it. Store numbers, not characters.

**Cost.** Each cell takes a fixed amount of work, and there are (2n - 1)² cells, so the time is O(n²). No answer can be faster, because every cell must be written. Beyond the grid we return, the extra space is O(1).

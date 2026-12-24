## Add up every block

One block is easy to add up. The hard part is that every cell has one, and neighbouring blocks share most of their cells.

The simplest way is to visit each cell, cut its block off at the edges of the grid, and add up what is left. The block runs from row `max(0, i - k)` to row `min(m - 1, i + k)`, and the columns work the same way.

The picture below does this for the fourth example, one cell per step. Watch the orange cells: they were in the block just before, and they are read again.

<figure data-figure="every-block"></figure>

It is correct, because each sum reads exactly its own block. But this grid has 9 cells, and the run makes 49 additions. A block can hold `(2k + 1)²` cells, so this takes O(m × n × k²) time. It uses O(1) space beyond the answer.

Stopping one short is the usual mistake here. On `mat = [[4, 6], [2, 5]]` with `k = 1`, a loop that ends before row `i + k` gives 4 for the first cell. The answer is 17.

## Running totals along each row

In one row, a block is a run of neighbouring numbers. If the row's running totals are stored, that run is one total minus another.

So store them first. Entry `c` of a row's totals is the sum of its first `c` numbers, and entry 0 is 0. A block's part of the row is the total where the block ends, minus the total where it starts.

The picture below shows the parts of each block. However wide a block is, each of its rows costs one subtraction.

<figure data-figure="row-parts"></figure>

A block has up to `2k + 1` rows, so this takes O(m × n × k) time. The totals take O(m × n) space. That is better, but a tall block is still slow.

## Running totals over the whole grid

The same idea works in both directions at once. Store the sum of every rectangle that starts at the grid's top-left corner. There is only one for each cell it can end at.

Let `table[r][c]` be the sum of every cell above row `r` and left of column `c`. Its first row and first column are zeros, since nothing lies outside the grid.

The picture below fills it. Watch the pink cells: they are in the total above and in the total to the left, so one copy is taken away.

<figure data-figure="build"></figure>

Now take any block. The total that ends at its last cell holds the block, the strip above it and the strip to its left. Both strips are stored totals too, so take them away. The corner they share has then gone twice, so add it back once.

The picture below does this for every cell. The first steps need only the green entry. The last step needs all four.

<figure data-figure="four-totals"></figure>

These totals are called 2D prefix sums. Adding back what was taken away twice is called inclusion-exclusion.

### Why it's correct

Count how often each cell is added. A cell in the block is only in the first total, so it counts once. A cell in one strip is added once and taken away once. A cell in the shared corner is added twice and taken away twice. Every other cell is in none of the four totals.

The block is cut off at the edges before any total is read, so every index is inside the table. The rows must be cut off with `m` and the columns with `n`. Using `n` for both goes unnoticed on a square grid. On the test with 6 rows and 2 columns, it cuts the lower blocks short and the answers come out wrong.

### Cost

Filling the table visits each cell once. Each answer then reads four entries, however large `k` is. So the time is O(m × n), and the table takes O(m × n) space.

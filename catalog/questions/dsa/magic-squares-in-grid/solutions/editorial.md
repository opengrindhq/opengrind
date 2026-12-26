## Check each 3 by 3 block

A block can look magic and still not be. Nine fives make every line add up to 15, but the numbers repeat. The block with rows `1 5 9`, `6 7 2` and `8 3 4` uses 1 to 9 once each, and its rows and columns all add up to 15. Only its diagonals are wrong.

So each block needs two tests: one for its numbers, and one for its lines.

### Every block is worth a look

A block is fixed by its top left corner. The corner needs two more rows below it and two more columns to its right. So a grid has `(rows - 2) × (cols - 2)` blocks. At most that is 8 × 8 = 64, so we can simply test them all. A grid with fewer than three rows or columns has none, and the answer is 0.

### The total is always 15

The lines must all have the same total, but the question doesn't say which. The nine numbers tell us. The picture below works it out.

<figure data-figure="why-fifteen"></figure>

The numbers 1 to 9 add up to 45, and three equal rows share it, so each row must add up to 15. The columns and diagonals must match the rows. Now a line can be checked alone: it adds up to 15, or the block fails.

### Two tests for each block

1. Put the nine numbers in order. They must be exactly 1, 2, 3, up to 9. A repeat, a zero or a number above 9 fails this at once.
2. Add up the three rows, the three columns and the two diagonals. All eight totals must be 15.

The picture below runs this on the fourth example, which has four blocks. Watch the two tests under the grid. The lower one stays empty when the numbers have already failed.

<figure data-figure="each-block"></figure>

The top right block is the one to remember. Its numbers pass, and so do its rows and columns. Its diagonals add up to 12 and 6, so it fails.

### Why it's correct

The two tests together are the definition of a magic square. The first says each number from 1 to 9 appears once. The second says all eight lines are equal, because 15 is the only total they could share. Every corner that fits is tried once, so no block is missed or counted twice.

Stopping the loops one corner early is an easy slip. Then a grid that is exactly 3 by 3 has no block to test. On `block-off-by-one` that returns 0, but the answer is 1.

### Cost

Each block has nine numbers and eight lines, however big the grid is. So a block takes constant work, and the whole count takes O(rows · cols) time. We only keep one block's numbers and totals at a time, which is O(1) space.

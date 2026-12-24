## Check every rectangle

A block has four edges: a top row, a bottom row, a left column and a right column. The numbers can be negative, so a bigger block can have a smaller sum. We can't stop early when a sum gets too big.

The simplest way is to try every block. Adding up its cells each time would be slow, so store some totals first. Let `sums[r][c]` hold the total of every cell above row `r` and to the left of column `c`. A table like this is called a 2D prefix sum.

Any block then takes four lookups. Start with the total that reaches the block's bottom right cell. Take away the cells above the block, and the cells to its left. The corner that lies in both was taken away twice, so add it back once.

The picture below runs this on `[[1, 2], [3, 4]]` with target 3. The lower grid has a cell for every block. The labels say which rows and which columns the block covers.

<figure data-figure="every-block"></figure>

It is correct, because no block is skipped. But a grid of `n` rows and `m` columns has about `n²m²/4` blocks. For 100 by 100 that is about 25 million. This is O(n²m²) time, and O(nm) space for the stored totals. We need a way to settle many blocks at once.

## Fix two rows and count along the columns

Fix only the top and bottom rows. Every block with those two edges uses whole columns between them. So add up each column into one number, and the rows become a single line.

The picture below does this for `[[-1, 3, -2], [2, -4, 5]]`. When the bottom row moves down, one more row is added to the line. Nothing is added up twice for the same top row.

<figure data-figure="one-line"></figure>

A block is now a run of neighbours in that line, and we count the runs that sum to `target`. Walk along the line with a running total. A run's sum is the total at its end minus the total just before its start. So a run sums to `target` exactly when the total before it was the current total minus `target`.

We don't need to look at the starts one by one. A hash map counts how many times each running total has come up on this line. One lookup finds every start that works.

The picture below runs this on the same grid with target 3. Each step crosses out or counts every block that ends at one column. Watch the last column of rows 0–1: total 0 came up twice, so one look counts two blocks.

<figure data-figure="one-look"></figure>

### Why nothing is missed

Every block has one top row, one bottom row and one right column. We visit each such choice once. By then, the total before every possible left column is already in the table. So each block is judged once, at its right column.

Three details matter:

- **The table starts with total 0, counted once.** It stands for the empty start before the first column. Without it, the grid `[[5]]` with target 5 gives 0, not 1.
- **The table counts, and doesn't only remember.** On `[[1, -1, 1, -1]]` with target 0, storing each total once gives 3, not 4.
- **Each pair of rows gets a new table.** Totals from another line belong to other blocks.

### Cost

There are about `n²/2` pairs of rows, and each walks the `m` columns. A lookup takes constant time on average, so this is O(n²m) time. For 100 by 100 that is about half a million steps.

The line and the table hold at most about `m` entries each, so it is O(m) space. If the grid has many more rows than columns, fix two columns instead. The squared side is then the shorter one.

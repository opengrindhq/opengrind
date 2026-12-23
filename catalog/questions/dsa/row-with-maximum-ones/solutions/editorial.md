## Scan the rows, keeping the best so far

Counting the ones in a row is easy. The harder part is deciding, on the way down, which row to hold on to, above all when two rows tie.

One way is to write down every row's count, then search that list for the largest. It works, but it stores a number for every row, and almost all of those numbers are never needed again.

Once a row is beaten, it can never be the answer: the row that beat it is still there, with more ones. So we need to remember only one row, the best so far, and its count. Then each new row has one question to answer: does it have more ones than the best?

The picture below runs this on the fourth example. Watch the line across the chart. A row takes over only when its column rises above the line, and every row that loses is crossed out.

<figure data-figure="scan"></figure>

One row is left at the end, row 1 with three ones, so the answer is `[1, 3]`. Keeping one value and improving it as you go is called a running maximum.

### Why the right row is left

Each row is compared with the best of all the rows above it. After the last row, the best has been checked against the whole grid, so no row has more ones.

Ties work out because we go from top to bottom. A later row with the same count has a larger row number, so it must not take over. That is why the comparison is "strictly more".

### Three ways to get it wrong

- **Using "at least" in place of "more".** A later tied row then takes over. On `ties-three-rows`, where every row has two ones, that returns row 2, but the answer is row 0.
- **Comparing with the row just above.** On `neighbour-trap` the counts are 3, 1 and 2. Row 2 has more ones than row 1, but row 0 has the most. Compare with the best, not with the last row seen.
- **Starting with no row and a best count of 0.** In a grid of zeros, no row has more than 0 ones, so no row is ever chosen. The code starts the best count at -1, so row 0 always becomes the first best.

### Cost

Every entry is read once, so this takes O(m × n) time. A 100 by 100 grid is 10,000 reads. A row that is all ones would let us stop early, but most grids have none. The entries are in no order, so in the worst case every one must be read.

Only the best row's number and count, and the count of the current row, are kept. That is O(1) space.

## Every run of every row pair

A block can start at any row, end at any row, and the same goes for columns. Negative values make it harder. A block that sums to 5 can come back to 0 when it grows, so we can't stop early.

First, make the grid simpler. Fix a top row and a bottom row. Every block between those two edges uses the whole of each column between them. So add each column up into one number.

The picture below does this on the fourth example. Watch the line under the grid. When the bottom row moves down, only one more row has to be added to it.

<figure data-figure="one-line"></figure>

Now a block is a run of neighbours in that line. Its height is fixed, so the largest block for these two rows comes from the widest run that sums to 0.

The simplest way to find it is to try every start. From each column, add to the right and remember the last place the sum was 0. In the next picture, each step takes one start and measures every block from there.

<figure data-figure="every-start"></figure>

Don't stop at the first 0. With both rows fixed, the run from column 1 reaches 0 after two columns and again after three. Stopping early gives an area of 4, but the answer is 6.

There are about N²/2 pairs of rows, and each line has about M²/2 runs. So this takes O(N² × M²) time. The line takes O(M) space.

## Row pairs with first-seen totals

Each start adds up numbers that the start before it already added. One walk along the line can do better.

Keep a running total as you walk. **If the total is the same at two moments, the columns added in between sum to 0.** They changed nothing.

So we only need to know when each total first came up. Keep a table from each running total to the number of columns added at that moment. This is called a prefix sum with a hash map.

The picture below walks all three lines. At each column, look for the current total in the table. Watch the total 3 on the line for both rows.

<figure data-figure="first-time"></figure>

The total is 3 after one column, after three, and after four. The last of these matches the first, so columns 1 to 3 sum to 0. That run is 3 wide and 2 high, which gives 6.

### Why nothing is missed

Take any block that sums to 0. Its two edge rows get their own line. On that line, the running total before the block equals the total at its end. So when the walk reaches that end, the table holds the total, from that moment or an earlier one. The run we measure is at least as wide.

That is why the table must keep the first time and never overwrite it. The picture below makes that mistake on the single row 1, -1, 0, 0. It returns 2, but the answer is 4.

<figure data-figure="latest-time"></figure>

The table also starts with total 0 at 0 columns added. Without it, a run that begins at the first column has nothing to match. On the first example, that version returns 0 instead of 2.

### Cost

Each pair of rows needs one pass to update the line and one pass to walk it. That is O(N² × M) time. At 50 by 50, it is 1,275 pairs of rows with 50 columns each.

The line and the table hold at most M + 1 entries each, so the space is O(M). If the grid has far more rows than columns, fix pairs of columns instead, because the fixed side is the one that gets squared.

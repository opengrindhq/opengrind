## Sort the cells by diagonal

The rows are stored one after another, but we must read them on a slant. And a row may stop before a diagonal gets to it.

Every step down a row and left a column adds one to the row and takes one from the column. So row + column never changes along a diagonal. That sum is the diagonal's number.

Now each cell can say where it belongs. Give it two numbers:

1. its diagonal, row + column;
2. a row key: its row negated, so a lower cell has a smaller number.

Sort the cells by the first number, and by the second when the first is equal. Then read off the values.

The picture below does this on the second example. The list beside the grid is already sorted. Watch diagonal 1: the row keys −1 and 0 put 6 before 4.

<figure data-figure="sort-keys"></figure>

### Cost

With `n` cells in all, the sort takes O(n log n) time and the list takes O(n) space. That is fast enough here. But the sort compares cells to find a place that row + column had already given.

## One list per diagonal

Keep one list for each diagonal and call it a bucket. A cell in row `i` and column `j` goes straight into bucket `i + j`. Grouping by a number like this is called bucketing.

The picture below fills the buckets, taking the cells row by row. Watch row 1. It is too short to reach diagonal 2, and nothing has to be done about it.

<figure data-figure="fill"></figure>

The rows were taken from the top down, so each bucket holds its upper cells first. The answer wants the lowest cell first. So read each bucket backwards, in the order of the diagonals.

<figure data-figure="read"></figure>

### Why a new bucket is always the next one

The code adds a bucket only when `i + j` equals the number of buckets. It can never need to skip one. A cell's left neighbour is on the diagonal before it, and it was read just earlier. A cell in column 0 has the cell above it instead, because no row is empty.

### Why nothing is missed

Each cell is in one bucket, because it has one row + column. The buckets are read in order, so the diagonals are too. Two cells of one diagonal are never in the same row, so the scan always meets the upper one first.

### The traps

Reading a bucket from the front gives the diagonal upside down. The test `two-by-two` shows it.

<figure data-figure="top-first"></figure>

The first row does not give the width of the grid. On the test `later-row-longer`, a loop that trusts it reads two of the five cells.

<figure data-figure="short-width"></figure>

A third trap is slow, not wrong. You could take each diagonal `d` and look in every row from 0 to `d` for a cell. On the test `one-column`, with 100,000 rows of one cell, that is about 5 billion looks. The buckets touch only cells that exist.

### Cost

Each cell is added once and read once, so the time is O(n). Every bucket has at least one cell, so the buckets hold O(n) in all.

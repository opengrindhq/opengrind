## Multiply along every path

A path's product can look terrible one cell before the finish and still win. One more negative number turns it positive. So it is hard to say early which path is worth following.

The simplest plan is to follow them all. From each cell, go down, then go right, and carry the product along. At the finish, compare the product with the largest so far.

The picture below does this on a small grid with three paths. Watch the path that turns green at the end: its product is -1 until the very last cell.

<figure data-figure="all-paths"></figure>

It is correct, because every path is multiplied out. But a 15 by 15 grid has 40,116,600 paths. The time is O(2^(m + n)), since each move has up to two choices. The space is O(m + n), for the calls that are open along one path.

## Keep the largest and smallest product for each cell

Many paths meet in the same cell. From there on, they all have the same cells to choose from. So we can compare them where they meet, and forget most of them.

The tempting rule is to keep only the largest product into each cell. The picture below tries it on the same grid. Watch the middle cell of the bottom row: the -1 that comes from above is crossed out.

<figure data-figure="largest-only"></figure>

It returns 0, but the answer is 1. The number we forgot was the one the last -1 needed.

So which products can we safely forget? Take the products of all the paths into one cell, in order. The next cell multiplies every one of them by the same number. The picture below tries a negative number, then a positive one.

<figure data-figure="two-ends"></figure>

A positive number keeps the order. A negative number turns it round. Either way, the two ends of the order stay the ends, and a zero makes everything equal. So each cell needs only two numbers: its largest product and its smallest.

A path enters a cell from above or from the left. Each of those cells has two numbers, so there are at most four products to compare. The biggest is the new largest, and the least is the new smallest.

The picture below fills both tables on the larger grid. Watch the last cell: the 36 comes from the smallest product above it, -12.

<figure data-figure="both-ends"></figure>

Filling a table of answers from smaller ones already worked out is called dynamic programming.

### Why nothing is missed

Every path into a cell comes through the cell above or the cell to the left. Their largest and smallest products are already right when we read them. A product between those two stays between them after any multiplication, so it can't become a new end.

Two details break a near-miss:

- **Cells outside the grid.** The top row has nothing above it, so compare only the products that exist. Reading a missing cell as 0 makes `[[-1, 2]]` return 0, but the answer is -1.
- **The modulo.** Apply it once, at the end. A remainder no longer says which of two products is larger.

The product has at most 29 numbers of size 4, so it stays below 2^58 and fits in a 64-bit integer. JavaScript needs `BigInt` to hold it exactly.

### Cost

Each cell compares at most four products, so the time is O(m × n). The two tables take O(m × n) space. One row of each would do, since a cell reads only the row above and the cell to its left.

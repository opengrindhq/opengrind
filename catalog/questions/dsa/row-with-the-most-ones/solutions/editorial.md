## Count the ones in every row

One row is easy to count. The hard part is to avoid counting all of them.

The simplest way does count them all. Add up each row, since its sum is its number of ones. Remember the most ones so far and the row that has them. The picture below runs this on the fourth example.

<figure data-figure="every-cell"></figure>

Two cases are settled by how we start and compare:

- **A tie.** A row replaces the best only when it has strictly more ones, so the earlier row stays. Replacing on an equal count is the usual slip. On `tie-later-row` it returns 2, but the answer is 1.
- **No ones at all.** The best row starts at -1 and the most ones at 0. If no row beats 0, the answer is still -1.

With `n` rows and `m` columns this is O(n × m) time and O(1) space. At most 100 by 100 cells makes 10,000 reads, which is fast enough here. But it never uses the order inside a row.

## Walk the boundary of the ones

The ones of a row sit together at its right end. So if a cell is 1, every cell to its right is 1. If it is 0, every cell to its left is 0.

Say the most ones so far is 2. The next row matters only if it has at least 3 ones. Then the third cell from the right must be a 1. **That one cell decides whether the row can win.**

- **It is 0.** The row has at most 2 ones. Skip it.
- **It is 1.** The row is the new best. Go on left while the cells are 1, to find its full count.

The picture below runs this on the same grid. Watch the crossed-out cells. Each new best crosses out its columns in every row below, so the cell to check only ever moves left.

<figure data-figure="walk"></figure>

Counting every row read all 30 cells. This walk reads 9. Its path goes only left and down, like a flight of stairs, so it is called a staircase walk.

### Why nothing is missed

A row is skipped only when its deciding cell is 0, or when the best row is already all ones. Either way it can't have more ones than the best, and a tie goes to the earlier row. Every other row is counted to its first 0, so its count is exact.

### The trap: a best row that is all ones

Then there is no deciding cell: its column would be -1. Check for that before reading. In Python, column -1 is the last cell, so without the check a later row wins by mistake. On `every-row-same` that returns 2 instead of 0. In other languages the read is outside the row.

### Cost

Each 1 we read raises the most ones so far, and that can happen at most `m` times. Each 0 we read ends its row, so there are at most `n` of those. That is O(n + m) time. We keep only the best row, its count and a few positions, so space is O(1).

A binary search in each row also uses the order. It takes O(n log m) time, because each row starts its search afresh.

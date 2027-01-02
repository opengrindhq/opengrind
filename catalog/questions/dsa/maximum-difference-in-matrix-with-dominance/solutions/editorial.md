## Read every partner of every cell

The largest value in the grid and the smallest may not form a pair. The value we subtract from must sit strictly lower and strictly further right. So the position of each cell matters as much as its value.

Fix the cell to subtract. Call the cells strictly below it and strictly to its right its partners. We always subtract the same value, so the largest partner gives the largest difference.

The simplest way is to read all the partners of every cell. The picture below does this on the first example.

<figure data-figure="every-pair"></figure>

It is correct, because every cell that has a partner gets its turn. But the same cells are read again and again. An N by N grid has about N⁴ / 4 pairs, so this is O(N⁴) time and O(1) space. At N = 100 that is about 25 million pairs, which is too slow in Python.

## Largest value below and to the right

The partners of a cell always form a block that reaches the bottom-right corner. So let's work out the largest value of every such block once, and reuse it.

Name a block by its top-left cell. It runs from that cell to the bottom-right corner of the grid. The picture below builds one block from two smaller ones.

<figure data-figure="two-blocks"></figure>

So the largest value of a block is the largest of three numbers:

- the cell itself
- the largest value of the block that starts one row down
- the largest value of the block that starts one column to the right

The two smaller blocks overlap. For a sum that would count some cells twice. For a largest value it changes nothing.

Each block needs the ones below and to the right, so we start at the bottom-right corner and work backwards. The picture below fills the table. A blue table cell is a smaller block that supplies the value. With none, the cell itself is the largest.

<figure data-figure="fill"></figure>

Filling a table from answers already worked out is called dynamic programming. This one is often called a suffix maximum, because each block runs to the end of the grid.

### Use the table

The partners of `(c, d)` are the block that starts at `(c + 1, d + 1)`. Its largest value is one read away.

<figure data-figure="compare"></figure>

The differences are 4, -1, 3 and -10, so the answer is 4.

### Why nothing is missed

Take the best pair. When its second cell has its turn, its first cell is somewhere in the block we look up. So the table's value is at least as large as that first cell's. The value is also a real partner, so the difference is one we may return.

### The traps

It is tempting to compare a cell with its own table entry. That block also holds the cell itself, its row and its column. The picture below runs this mistake on a grid of negative numbers.

<figure data-figure="own-block"></figure>

Negative numbers catch two more mistakes. The best answer can't start at 0, because every difference may be negative. The second example's answer is -7. The border outside the grid can't hold 0 either, because 0 would beat every negative value. The code uses -10⁹, which is lower than any value or difference.

### Cost

Filling the table takes one comparison of three numbers for each cell. The second pass does one read and one subtraction for each cell. That is O(N²) time. The table has one entry for each cell, plus a border row and column, so it is O(N²) space.

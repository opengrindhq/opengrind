## Scan the row and column of each black pixel

Whether a pixel is lonely doesn't depend on the cells touching it. It depends on every cell of its row and every cell of its column.

The simplest way is to go and look. For each black pixel, read along its row for another black one. If the row is clear, read down its column. If both are clear, the pixel is lonely.

The picture below does this on the first example. Watch the first pixel: its row is clear, but its column is not.

<figure data-figure="look-around"></figure>

It is correct, because it checks the rule word for word. But the same lines are read again and again. Two black pixels in one column can each read that whole column, and nothing is remembered between them.

There can be `mn` black pixels, and one search reads at most `m + n` cells. So the time is at most O(mn(m + n)). A search stops at the first black pixel it meets, so it is often shorter. The space is O(1).

## Count black pixels per row and per column

A pixel doesn't need to know where the others are, only whether there are any. One number for its row and one for its column say that.

If a row holds exactly one black pixel, a black pixel in that row must be the one. The same goes for a column. So a black pixel is lonely when its row's count and its column's count are both 1.

Every pixel in a row shares that row's count, so we work it out once. One pass over the picture fills all the counts. Each black pixel adds one to its row's count and one to its column's count.

<figure data-figure="count"></figure>

A second pass goes over the black pixels again. This time each one reads two numbers, however long its row and column are. Watch the two counts: one green and one red is not enough.

<figure data-figure="check"></figure>

### Why two passes

A count is only final when the whole picture has been read. In the first example, the pixel at row 0, column 1 looks alone until row 1 is read. Deciding during the first pass would count it by mistake.

### The near misses

- **Reading one count only.** On `lonely-trap`, each of the three rows holds one black pixel, but two of them share a column. The row counts alone give 3, and the answer is 1.
- **Forgetting to check that the cell is black.** In the first example, the white cell at row 0, column 0 also has two counts of 1. The counts say how many black pixels are in its lines, not that it is one of them.

### Cost

Each pass visits every cell once and does constant work there, so the time is O(mn). There is one count for each row and one for each column, so the extra space is O(m + n).

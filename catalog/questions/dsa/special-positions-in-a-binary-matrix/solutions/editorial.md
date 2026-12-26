## Scan around each one

A 1 can look alone among its neighbours and still not be special. Another 1 at the far end of its row, or at the bottom of its column, is enough to spoil it.

The simplest way is to go and look. For each 1, read along its row for another 1. If the row is clear, read down its column. If both are clear, the cell is special.

The picture below does this on the fourth example. Its four 1s are all different: one shares both its row and its column, one only its row, one only its column, and one shares neither.

<figure data-figure="look-around"></figure>

It is correct, because it checks the rule word for word. But it forgets what it reads. The first two 1s both search the top row, and neither tells the other what it found.

There can be up to `m · n` cells holding a 1, and one search reads at most `m + n` cells. So the time is at most O(m·n·(m+n)). A search stops at the first other 1, so it is often shorter. The space is O(1).

## Count each row and column once

A 1 doesn't need to know where another 1 is, only whether there is one. The number of 1s in its row answers that. If that number is 1, the cell itself is the one counted, so it is alone there. The same holds for its column.

So a 1 is special exactly when its row's count and its column's count are both 1.

Every cell in a row shares the same row count, so we work it out once. One pass over the grid fills all the counts: each 1 adds one to its row's count and one to its column's count.

<figure data-figure="count"></figure>

A second pass visits each 1 again and reads its two counts. Watch their colours: one green and one red is not enough.

<figure data-figure="check"></figure>

### Why two passes

A column's count is final only when the last row has been read. In the fourth example, the count of column 0 is 1 until the middle row raises it to 2. On `column-clash`, deciding during the first pass counts the top 1 before the 1 below it is seen. It returns 1, and the answer is 0.

### The near misses

- **Reading only the row's count.** On `column-clash`, each 1 is alone in its row, but they share a column. The row counts alone give 2, and the answer is 0.
- **Forgetting to check that the cell holds a 1.** In the fourth example, the 0 at row 1, column 3 also has two counts of 1. The counts say how many 1s are in its row and column, not that this cell is one of them. Skip the check and the result is 4 instead of 1.

### Cost

Each pass visits every cell once and does constant work there, so the time is O(m·n). There is one count for each row and one for each column, so the extra space is O(m + n).

## Join the rows and sort

Every row is in order and every column is in order, but the grid as a whole is not. The next value after a cell may be in any row.

The simplest way ignores the grid. Copy every value into one list and sort it. The picture below shows why the sort can't be skipped.

<figure data-figure="joined-rows"></figure>

Reading column by column is just as wrong, although it works on the first example. On the rows 1, 2, 3, then 4, 5, 6, then 7, 8, 9, it starts 1, 4, 7, 2.

There are n × n values, at most 10,000, so this is fast enough. Sorting takes O(n² log n) time. A library sort can also need working room that grows with the list, so we count O(n²) space. It is a fine answer, but it sorts values that were already in order along each row.

## Take the smallest front each time

Build the answer one value at a time. Which value comes next?

Call the first value not taken yet in a row its **front**. The row is sorted, so nothing left in it is smaller than its front. That holds for every row, so the smallest value left in the whole grid is one of the fronts.

So we only compare the fronts, never the values behind them. Take the smallest front and add it to the answer. The next value of that row becomes its new front.

To find the smallest front quickly, keep the fronts in a min-heap. That is a structure that hands back its smallest item quickly. Each item also holds its row and column, so we know which value to put in next. The picture below runs this. Watch 30: it becomes a front early, then waits while the rows below catch up.

<figure data-figure="smallest-front"></figure>

This is called a k-way merge: several sorted lists become one, always taking the smallest front.

### What can go wrong

- **No new front.** If a row's next value never enters the heap, the rest of that row is lost. On `rows-interleave-2`, that mistake returns only 1, 2.
- **A finished row.** When a row's last value is taken, no value replaces it. The heap shrinks, and the work ends when it is empty.
- **Equal fronts.** Either may go first, because the answer looks the same. The other one stays in the heap for its own turn, so every repeat is kept.

### Cost

Each of the n² values enters the heap once and leaves once. The heap never holds more than n items, so each of those moves takes O(log n) time. The total is O(n² log n) time.

That is no faster in growth than sorting everything. What we save is room: the heap needs O(n) space beyond the answer.

We only used the order along the rows. The columns could be in any order and this would still work.

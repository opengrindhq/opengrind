## Try every walk

The hard part is that a step costs money too, and its price depends on the cell you leave. So a cheap cell can be a bad place to be. You can't tell from its value alone.

The picture below shows the tempting shortcut going wrong. The walk starts on the smallest top cell and always takes the step that adds least. Watch what it ends up paying.

<figure data-figure="greedy"></figure>

No single step is safe to pick on its own, so the simple fix is to try them all. From a cell, ask each cell of the next row for the least cost from there to the bottom. Add the price of the step to each answer. Keep the smallest sum, and add this cell's own value. A bottom cell answers with its value.

Step through the picture. There is one tree for each top cell, and each line carries the price of its step. Watch the 0 and the 5 in the middle row.

<figure data-figure="every-walk"></figure>

This is correct, because every walk is one route down one of the trees. But it is slow. Each row multiplies the number of walks by `n`, so there are `n^m` of them. That is O(n^m) time. The recursion goes one call deep per row, so it takes O(m) space.

## Fill in the cheapest totals row by row

The trees work out the same cells again and again. Yet what comes after a cell never depends on how the walk got there. The next price is set by the cell's value and the next column, and by nothing earlier.

So one number per cell is enough: the least total of a walk from the top row down to it. For a cell in column `j`:

- way in from a cell above = that cell's least total + the price of leaving it for column `j`
- least total = the cheapest way in + the cell's own value

In the picture below, each step tries one way in. The blue cell is the one being left, the orange number is the price, and the purple cell is where the step lands. Watch the price: its line is the *value* of the blue cell, and its column is the column of the purple one.

<figure data-figure="totals"></figure>

Eight sums give the answer here. The bottom 2 can be reached for 10 or 12 before its own value is added, so nobody needs the 12 again. This is dynamic programming: each answer is built from smaller answers that are already final.

### Why nothing is missed

Take the cheapest walk, and suppose it reached some cell for more than that cell's least total. We could swap in the cheaper way down to that cell. Everything after it would cost the same, so the whole walk would get cheaper. That can't happen to the cheapest walk.

Three mistakes break it:

- **Looking the price up with the wrong cell.** The line of `move_cost` is the value of the cell you leave. Using the value of the cell you land on, with the column you left, gives 11 on the first example. The answer is 9.
- **Starting only from the smallest top cell.** On the first example that gives 14. The best walk starts on the 3, not on the 1.
- **Writing new totals over the old ones.** The second cell of a row would then read a total from its own row. With `grid = [[2, 1], [3, 0]]` and `move_cost = [[8, 10], [9, 9], [1, 2], [10, 8]]`, that gives 6. The answer is 4.

### Cost

Below the top row there are `(m - 1) * n` cells, and each one tries `n` ways in. That is O(m · n²) time, about 122,500 sums for the largest grid. A row reads only the totals of the row above, so two rows of totals are enough. That is O(n) space.

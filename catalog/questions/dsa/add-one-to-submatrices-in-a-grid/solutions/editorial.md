## Paint every cell of each rectangle

One query is easy to apply. The trouble is that a rectangle can cover the whole grid, and there can be thousands of queries.

Start with the direct way. For each query, visit every cell of its rectangle and add 1. The picture below runs this on the third example, `queries = [[0, 0, 1, 2], [1, 0, 2, 0]]` on a 3 by 3 grid. Each blue cell is one write.

<figure data-figure="paint"></figure>

It does exactly what the question says, so it is correct. But 10,000 queries that each cover a 500 by 500 grid need 2.5 billion writes. That is O(q × n²) time for `q` queries. The grid we return takes O(n²) space, and nothing else is kept.

## Mark the corners, then add up the marks

Every write inside one rectangle adds the same 1. So we want to write a rectangle down once, in a few cells, and fill in the counts at the end.

Give a mark a wider reach than a cell. A mark counts in its own cell and in every cell below it, right of it, or both. The picture below uses such marks to build one rectangle, two rows by two columns. Watch the bottom-right cell.

<figure data-figure="four-marks"></figure>

So a rectangle of any size is four marks: +1 at its top-left corner, −1 just past its right edge, −1 just past its bottom edge, and +1 past both.

The next picture writes the marks for the third example. A rectangle can end in the last row or column, so the grid of marks, `diff`, has one spare row and one spare column.

<figure data-figure="place-marks"></figure>

Two rectangles can need a mark in the same cell. So we add to a cell and never overwrite it.

### From marks to counts

A cell's count is the sum of every mark that reaches it. Adding up that whole block again for each cell would be slow. But the counts above and to the left are already done, and they hold most of the sum.

<figure data-figure="one-count"></figure>

So each count is its mark, plus the count above, plus the count on the left, minus the count one up and one left. Outside the grid there are no marks, so a missing neighbour counts as 0. Going row by row, those neighbours are always ready.

<figure data-figure="add-up"></figure>

A grid of marks like this is called a 2D difference array. Its counts are 2D prefix sums: each one is the sum of a block that starts at the top-left cell.

### Why it's correct

Take one query and one cell. Inside the rectangle, only the first +1 reaches the cell, so the query adds 1. To the right of it, or below it, one −1 also reaches and the query adds 0. Past both edges all four marks reach, and they add up to 0. Above it or left of it, no mark reaches at all. So a count is the number of rectangles that cover the cell. The order of the queries doesn't matter, because each mark is only added.

### The mark that is easy to forget

Past both edges, the two −1 marks overlap. The picture below leaves out the second +1, for one query on a 3 by 3 grid.

<figure data-figure="no-fourth-mark"></figure>

### Cost

Each query makes four writes, however large its rectangle is. Then each cell is worked out once from at most three neighbours. That is O(n² + q) time. At the largest size it is 40,000 writes and about 251,000 cells. The grid of marks takes O(n²) space, the same order as the answer.

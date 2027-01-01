## Recount each submatrix from scratch

A grid can hold a huge number of submatrices. But ours must contain the top-left cell, so that corner never moves. Only the bottom-right cell is left to choose.

So there is one submatrix for each cell of the grid. The simplest way is to take each cell as the bottom-right one, and count every `X` and `Y` in its submatrix. If the two counts are equal and there is at least one `X`, add one to the answer.

The picture below runs this on the fourth example. Watch how few cells are new at each step.

<figure data-figure="recount"></figure>

It is correct, because every cell gets its turn. But a grid of 1000 by 1000 cells has a million submatrices, and many are large. Together they take about 250 billion reads. That is O(rows² × cols²) time and O(1) space, far too slow.

Nearly all of those reads are repeats.

## Running totals for each column

Take away the last row of a submatrix. What is left is another submatrix that holds the corner, and we counted it one row earlier. So only the last row is new.

The picture below splits one submatrix this way.

<figure data-figure="split"></figure>

We go through the grid row by row, left to right. Two parts make each new submatrix:

- **The part above.** Its counts were stored when we did the row above.
- **This row so far.** Its counts grow by one cell each time we move right.

What should we store? Equal counts mean that `X` minus `Y` is 0, so we keep that difference. An `X` adds 1, a `Y` takes away 1, and a dot changes nothing.

The difference alone is not enough. A submatrix of only dots also has difference 0, but it holds no `X`. So we keep the `X` count as well.

The picture below runs this on the fourth example. Each step adds the blue part and the orange part, then checks the two results.

<figure data-figure="walk"></figure>

The picture keeps every result so you can look back. The code needs only the newest result in each column, because that is the only one the next row reads. So `diff[c]` and `xs[c]` are one number per column, updated in place.

Totals that grow as you go, so that no part is added up twice, are called prefix sums. Here they run in two directions: along the row, and down the columns.

### Why it is correct

The part above and this row so far share no cell. Together they cover the whole submatrix. So adding their counts gives the exact counts for it, and each bottom-right cell is checked once.

Two mistakes are easy to make:

- **Checking only the difference.** On `dots-row`, a single row of two dots, that returns 2. The answer is 0.
- **Clearing the column totals at each new row.** This forgets the rows above. On the first example it returns 2, but the answer is 3.

### Cost

Each cell is read once, with a few additions, so the time is O(rows × cols). That is a million cells for the largest grid. We store two numbers for each column, so the space is O(cols).

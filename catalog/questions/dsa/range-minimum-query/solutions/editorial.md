## Scan each query

One query is easy: read its range and keep the smallest value. The trouble is that there may be 10,000 queries, and their ranges overlap.

Start with the plain scan anyway. For each query, set the best to the value at `left`, then read on to `right`.

The picture below runs it on the first example, one query a step. Watch the blue cells pile up in the same columns.

<figure data-figure="scan"></figure>

It is correct, because every value in the range is read. But a query can cover the whole list. With 10,000 queries over 10,000 values, that is up to 100 million reads. The time is O(n × q), and the extra space is O(1). We want each query to use work that is already done.

## Sparse table of block minimums

The list never changes, so we can work out some answers before any query arrives. Storing the answer to every range would do it, but 10,000 values have about 50 million ranges.

We can store far fewer, because a range can be covered by two shorter ones that overlap. The picture below answers a query over three values from two stored pairs.

<figure data-figure="overlap"></figure>

Overlap would spoil a sum. It can't spoil a minimum, because seeing a value twice never makes a new smallest.

### Which blocks to store

Call a run of neighbours a block. Store the smallest value of every block whose length is a power of two: 1, 2, 4, 8 and so on. These lengths are enough. The largest power of two that fits in a range is always more than half of it, so two such blocks reach across.

Building them is cheap too. A block of 4 is two blocks of 2 side by side, and a block of 2 is two single values. In the picture below, each new cell is the smaller of two cells in the line above it.

<figure data-figure="build"></figure>

The dots are starts where the block would run past the end of the list, so nothing is stored there. This grid of block answers is called a sparse table.

### Answering a query

Take the largest power of two, `size`, that fits in the range. Read the block that starts at `left`, and the block that ends at `right`. That second block starts at `right - size + 1`. The smaller of the two is the answer.

<figure data-figure="lookup"></figure>

### Why nothing is missed

Both blocks stay inside the range, so no outside value can get in. Together they are at least as long as the range, so no value inside is left out. The smallest value is in one block or in both, and either way it is found.

The `+ 1` matters. Without it, the second block ends one index before `right`. On `finish_times = [9, 8, 7, 6, 1]` with the query `[0, 4]`, that mistake never reads the 1 and returns 6.

### Cost

There are about log n block lengths, and at most n starts for each. For 10,000 values that is 14 lines, about 120,000 cells. Each cell takes one comparison, so building takes O(n log n) time and space.

Each query reads two cells, whatever its length. All together the time is O(n log n + q).

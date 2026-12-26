## Scan every query

A trade turns ones off before it turns zeros on. The hard part is seeing what that is worth, and then finding the best one for thousands of queries.

The picture below makes one trade on the first example. Watch which cells are new ones at the end.

<figure data-figure="one-trade"></figure>

The block you turn off comes back, so it costs nothing. Its gain is the zeros on its left plus the zeros on its right.

Could the second step fill some other block of zeros? It could, but that never wins. The other zeros have a block of ones beside them, on the side facing the one we turned off. Starting the trade with that block gains the same zeros and more, and loses nothing.

So the simplest way takes each query on its own. Split its part of the string into blocks, and find the largest gain. Add it to the ones in the whole string.

<figure data-figure="scan"></figure>

This is correct but slow. With 100,000 queries that each cover 100,000 characters, it reads 10 billion characters. The time is O(n · q), for `n` characters and `q` queries, and the space is O(n).

## Store each block's gain once

From here on, a block means a block of ones. Its gain depends mostly on the string, so store it once, before any query. A query can still cut off some of the zeros it counts. The picture below shows which blocks that can happen to.

<figure data-figure="one-query"></figure>

Only the first and last blocks inside the query can lose zeros. We work those two out again for each query. All the others keep their stored gain.

### The largest gain in between

A long query can have thousands of blocks in between, so reading every gain is still slow. Store the largest gain for groups of neighbours too: two blocks, four blocks, and so on, doubling each time.

<figure data-figure="groups"></figure>

Two groups of the right size always cover the blocks in between. One starts at the first of them and the other ends at the last. This store is called a sparse table, and it answers with two reads.

### Finding the first and last blocks

A block that touches an end of the query has no zero on that side, so it can't be turned off. We need the first block that starts after `l`, and the last one that ends before `r`. The starts and ends are in order, so binary search finds both. The picture below runs this on the third example, where the second query has no block left.

<figure data-figure="touching"></figure>

### Why it's correct

Take a block between the first and last ones. The zeros on each side of it end at another block, and that block is inside the query too. So none of its zeros are cut. The first and last blocks are cut by hand, and blocks that touch an end are never considered. That covers every trade a query allows.

### The trap: using a stored gain as it is

The picture below skips the cut. The query starts partway through four zeros, and the run counts all four.

<figure data-figure="uncut"></figure>

### Cost

Finding the blocks takes one pass. The sparse table has about log n rows, each with at most one entry for each block. Each query does two binary searches and a few reads. The time is O((n + q) log n), and the space is O(n log n).

## Scan each range with a set

One query is easy: read its range and see whether a value repeats. The trouble is that there may be 100,000 queries, and their ranges overlap.

Start with the plain way. A set keeps each value once. So put the range into a set, and compare the size of the set with the length of the range. If the set is smaller, some value appeared twice.

The picture below runs this on the fourth example, one query a step. Watch the blue cells pile up in the same columns.

<figure data-figure="scan"></figure>

It is correct, because every value in the range is read. But one range can cover the whole array. With 100,000 queries over 100,000 values, that is up to 10 billion reads. The time is O(n × q), and the set takes O(n) space. We want each query to use work that is already done.

## Link each value back, then ask for the largest link

A repeat is a pair of equal values. The array never changes, so we can find those pairs once, before any query.

For each position, store its link: the index where the same value last appeared, or -1 if it never did. One pass finds them all, with a hash map from each value to the last index it was seen at.

<figure data-figure="links"></figure>

Now a query becomes a question about links. A range has a repeat exactly when one of its links leads to `l` or later. We needn't check the links one by one. If the largest link is less than `l`, so are all the others.

The picture below asks this for each query. Watch where the arrow lands, inside the range or before it. Then compare the last two. Dropping the 6 at index 1 is enough to make the range all different.

<figure data-figure="inside"></figure>

### Storing the largest links

Finding the largest link by reading the whole range would be slow again. So store some answers first. Call a run of neighbours a block. For every block whose length is 1, 2, 4, 8 and so on, store its largest link.

A block of 4 is two blocks of 2 side by side. So each new cell below is the larger of two cells in the line above it.

<figure data-figure="build"></figure>

This grid of block answers is called a sparse table.

### Answering a query

Take the largest power of two that fits in the range. It is more than half the range's length. So one block from the left end and one block up to the right end cover everything between them. They may overlap, which is fine: reading a link twice can't change the largest.

<figure data-figure="lookup"></figure>

### Why it's correct

Suppose a value repeats in the range. Take two of its places with no other copy between them. The later one links to the earlier one, which is at `l` or later, so the largest link is too. The other way round, a link from inside the range to `l` or later joins two equal values, both in the range.

Two details break a near-miss:

- **The link must go to the nearest earlier copy.** Suppose the map keeps the first index instead. On four zeros with the query `[1, 2]`, index 2 then links to 0, outside the range, and the repeat is missed.
- **Compare with `l`, and strictly.** A link equal to `l` leads to the first position of the range, so that is a repeat. In the fourth example, the query `[1, 4]` has exactly this.

### Cost

Links take one pass. There are about log n block lengths, with at most n blocks each, so building takes O(n log n) time and space. For 100,000 values that is 17 lines. Each query reads two cells, so all together the time is O(n log n + q).

### With less memory

These links have a helpful property: each one leads backward. So a position before `l` links to somewhere before `l` as well, and it can never raise a false alarm. The largest link from index 0 up to `r` therefore gives the same answer as the largest from `l` to `r`.

One running maximum over the links is then enough, for O(n + q) time and O(n) space. The sparse table is the tool that still works when positions before `l` can spoil the answer, as in a range minimum.

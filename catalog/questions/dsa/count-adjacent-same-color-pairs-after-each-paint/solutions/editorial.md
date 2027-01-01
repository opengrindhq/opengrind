## Recount every pair after each paint

Each query paints one cell, but the answer is about the whole row. The direct way is to do exactly what is asked. Paint the cell, then check every pair of neighbours and count the ones that match.

A pair matches when its two cells hold the same color and that color is not 0. Two uncolored cells both hold 0, so without that second check they would count by mistake.

The picture below runs this on five cells and eight paints. The grid has a row for each paint and a column for each pair. Compare each row with the one above it: which columns changed?

<figure data-figure="recount"></figure>

This is correct, because every count is read from the row as it stands. But `q` queries on `n` cells take about `n × q` checks. At 100,000 of each, that is 10 billion, which is too slow. The time is O(n × q). The colors and the list of checks take O(n) space, beyond the answer list.

## Update only the pairs next to the painted cell

One paint changes one cell. A pair without that cell holds the same two colors as before, so it still matches, or still doesn't. Only the pairs that include the painted cell can change. There are two at most: one with the cell on its left and one with the cell on its right.

So keep the count from one query to the next, and fix it for those pairs:

1. Before painting, count how many of them match. Call this `lost`.
2. Paint the cell.
3. Count how many of them match now. Call this `gained`.
4. Add `gained - lost` to the count.

The picture below runs this on the same paints. The braces mark the pairs we check. In the grid, every cross is a check that the recount made and we skip.

<figure data-figure="kept-count"></figure>

Watch the last three paints. One loses a match and gains another, so the count stays at 3. The next breaks two matches at once, so the count falls to 1. The last repaints a cell with its own color. That needs no special case: the checks before and after agree, so they cancel.

### Why it stays right

Before the first query the count is 0, and no pair matches. Suppose the count is right before a paint. Taking off `lost` leaves the matches among the pairs that don't include the painted cell. Those pairs did not change. Adding `gained` puts back the rest, read with the new color. So the count is right after the paint too.

### The mistake to avoid

It is easy to add the new matches and forget the old ones. That works until a cell that already has a match gets a different color. The picture below shows it on three cells.

<figure data-figure="never-removed"></figure>

Two more details matter:

- **Count `lost` before you paint.** After the paint the old color is gone, and both checks would read the new one.
- **Check that the neighbour exists.** The first cell has no left neighbour, and the last cell has no right one. In Python, index `-1` quietly reads the last cell instead of failing.

### Cost

Setting up the row takes O(n). Each query then makes at most four checks, whatever the size of the row. The time is O(n + q). The colors take O(n) space, beyond the answer list.

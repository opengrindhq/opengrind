## Write every cell on each update

Keep the grid itself. An update loops over every cell in its block and sets it to the new value. A query is then a single lookup.

This is correct and simple, and at these limits it is fast enough: at most 500 updates of 10,000 cells each is about 5 million writes. The cost sits in the updates: one block can cover the whole grid, so a single update may write 10,000 cells, and that grows with the grid. Time is O(rows × cols) per update and O(1) per query. Space is O(rows × cols).

## Log each update and look back on query

Leave the grid alone when an update arrives. Append the block and its value to a list. To read a cell, walk the list from the newest entry back to the oldest. The first entry whose block covers the cell holds the cell's value. If no entry covers it, the starting grid does.

Walking from the newest end is what makes this right. A later update paints over an earlier one, so the newest covering entry is the one that counts.

Take the first example, starting grid `[[2, 5], [6, 1], [3, 8]]`. Read cell (0, 1) before any update: it is 5. Paint rows 0 to 1, columns 0 to 1 with 4. Now (0, 1) reads 4, the newest entry that covers it. Cell (2, 0) is outside that block, so no entry covers it and it still reads 3. Paint (1, 0) through (2, 0) with 7. Cell (2, 0) now reads 7. Cell (2, 1) is covered by neither update, so it reads its starting 8.

Time is O(1) per update and O(u) per query, where u is the number of updates so far. Space is O(rows × cols + u). With at most 500 calls, a query never walks more than 500 entries.

## Scan around each one

For every cell that holds a 1, check its row and its column for any other 1. If there is none in either, the cell is special.

Each check reads up to `m + n` cells, and there can be up to `m · n` ones. That is O(m·n·(m+n)) time and O(1) space. At 100 by 100 it is a couple of million reads, so this is fine for the limits.

## Count each row and column once

Three passes do all the work. The first counts the ones in each row. The second counts the ones in each column. The third checks each cell: it is special when it holds a 1, its row count is 1 and its column count is 1.

No cell is ever scanned again, so this is O(m·n) time and O(m + n) space.

Take the grid `[[0, 1, 0], [0, 0, 1], [1, 0, 0]]`. Every row count is 1, and so is every column count. Each of the three ones passes the check, so the answer is 3.

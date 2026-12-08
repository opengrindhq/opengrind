## Search from each cell separately

Find the first island. A bridge leaves it from some land cell, so try every cell of the island as a start. From each start, run a search through water only, counting flipped cells, and stop at the first step onto the other island. The smallest count over all starts is the answer.

This is correct, but each start repeats the whole search. With an island of a cells on an n by n grid, the time is O(a × n²), which is far too slow when the islands are large.

## Search outward from the whole first island at once

Start with the first island. Collect its cells with one search, and put every one of them in a queue with a count of zero. Then search outward through water. Each step into water costs one flip, so the count of a cell is the number of water cells on the way to it.

Because every step costs the same, the search reaches cells in order of their count. The first time a step lands on land that is not part of the first island, the count of the cell it came from is the answer. Every cell is visited at most once, so the time is O(n²) and the space is O(n²).

Walk through `[[1, 1, 0], [0, 0, 0], [0, 0, 1]]`. The first island is the top-row pair. The layers are:

| Count | Cells reached | Note |
|---|---|---|
| 0 | (0,0), (0,1) | the first island |
| 1 | (0,2), (1,0), (1,1) | water, one flip each |
| 2 | (1,2), (2,0), (2,1) | (1,2) and (2,1) are next to (2,2) |

From (1,2) the next step lands on (2,2), which is land of the other island. The count at (1,2) is 2, so the answer is 2.

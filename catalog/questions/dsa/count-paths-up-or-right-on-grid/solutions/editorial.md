## Walk every path

Paths can start in many cells and stop in many cells. Blocked cells decide which ones survive, so the grid's size alone doesn't give the count.

The simplest way is to walk them all. Stand on an empty cell and ask how many ways there are to go on. The next move is up or right. So ask the empty cell above and the empty cell to the right, and add their answers. In the rightmost column the path stops, so the answer there is 1.

`walk(row, col)` does this. Call it once for each empty cell of the bottom row, and add the results.

The picture below runs it on a small grid with three blocked cells. Each box is a call. Watch the blue cell: every path that reaches it asks the same question again.

<figure data-figure="every-path"></figure>

It is correct, but each path is counted by its own call at the end. An open 16 by 16 grid already has 300,540,195 paths. The time can grow as O(4ⁿ), and here `n` goes up to 1,000. The calls waiting on each other take O(n) space.

## Count from the bottom row up

The fix is to work out each cell once. Turn the question around: how many paths arrive at each cell?

The last move into a cell came from below or from the left, never both. So add those two counts. An empty cell in the bottom row gets one more, for the path that starts there. A blocked cell counts 0, so nothing passes through it.

Go up from the bottom row, and left to right in each row. Then both counts a cell needs are ready before it.

The rightmost column is different, because paths stop there. Add its count to the answer, and pass nothing up. In the picture below, watch the last cell of the top row. Three paths stop just under it, and none of them climbs in.

<figure data-figure="count-in"></figure>

Building each count from smaller counts already kept is called dynamic programming.

### Keep only two rows

A count reads only the row below and the cell to its left. So the code keeps two lists: `below`, the finished row, and `row`, the one being filled. The picture below takes the same grid one row at a time.

<figure data-figure="two-rows"></figure>

The code never writes the last place of `row`. It stays 0, so `below` has nothing to pass up in the rightmost column.

### Why it is right, and what breaks it

Every path into a cell has exactly one last move, or it starts there. So each path is counted once at each cell it visits. It visits exactly one cell of the rightmost column, the one where it stops. Adding that column counts every path once.

Letting paths climb the rightmost column breaks this. On an open 2 by 2 grid, that mistake counts the same path at two cells and returns 5 instead of 3.

Writing over a single list has a trap too. A blocked cell's place still holds the count from below, so it must be set to 0. Skipping it on the grid in the picture returns 9 instead of 6. A fresh `row` of zeros avoids this.

### Cost

There are `n × n` cells, and each takes a few additions, so the time is O(n²). Two lists of `n` counts take O(n) space.

The counts grow very fast, so each sum is reduced modulo `1000000007` as it is made. Taking the remainder early doesn't change the remainder of the final sum.

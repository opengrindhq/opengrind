## Distance to the centre

The title makes you expect squares inside squares, but the rule draws something else. A cell has two distances, one to the middle row and one to the middle column. The work is to find both and use the right one.

**The slow way first.** For each cell, walk one row at a time to the middle row and count the steps. Then walk one column at a time to the middle column. Take the smaller count and add 1. This is right, but it counts the same steps again for every cell. For n = 100 the grid has 39,601 cells, and the walks take almost 4 million steps. In general that is O(n³).

**The insight.** A cell's position already says how far it is, so there is nothing to walk. The middle is at `mid = n - 1`. Row `i` is `abs(i - mid)` rows away, and column `j` is `abs(j - mid)` columns away. Two subtractions replace the walk.

The picture below fills the grid for n = 3 one row at a time. Watch the tints: they say which of the two distances is the smaller one, and so decides the cell.

<figure data-figure="row-by-row"></figure>

**Why it is correct.** The statement defines each cell by its own two distances, and `abs` gives both exactly, on either side of the middle. No cell needs another cell's value. The loops visit every row and column once, so no cell is missed.

The middle row has distance 0 in every cell, so all of it holds 1. The middle column does too. Values grow only when both distances grow, which is towards the corners.

**The trap: the larger distance.** It does give squares inside squares, so it looks like what the title promises. The picture below shows both grids for n = 3.

<figure data-figure="smaller-or-larger"></figure>

The top middle cell tells them apart. It is on the middle column, so it must hold 1. The larger distance makes it 3. The example `example-1` catches this as well. For n = 1 the two agree, because the only cell has both distances 0.

**The other trap: two-digit values.** The corners hold n, so from n = 10 on a value can take two digits. Storing numbers is safe. Building the rows as text, or keeping only the last digit, is not.

<figure data-figure="ten-in-one-cell"></figure>

Both ideas pass every grid up to n = 9 and fail on `n-ten`.

**Cost.** Each cell takes a fixed amount of work, and there are (2n - 1)² cells, so the time is O(n²). The grid we return takes O(n²) space, and the loops keep only a few numbers beside it. The output has that many cells, so no answer can write it in less time.

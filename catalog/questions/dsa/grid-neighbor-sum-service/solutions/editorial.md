## Search the grid on every call

A call gives you a value, but its neighbors depend on where that value sits. The grid can't tell you that directly.

The simplest way is to look for it. Go through the cells row by row until the value turns up. Then add the four cells the call asks for, leaving out any that fall off the grid.

The picture below follows two calls about the same value, 8. It shows only the search, one row at a time.

<figure data-figure="search-again"></figure>

This is correct, because every value is in the grid and appears once. But a search may read all n² cells, so a call takes O(n²) time. It needs O(1) space beyond the grid.

Compare the two halves of the picture. The second call read the same cells to learn the same thing. Adding up the neighbors takes at most four cells. The search is nearly all the work.

## Record every cell once, then look it up

The grid never changes after the constructor runs. So a value's cell never changes either. Find every cell once, at the start, and no call has to search again.

The constructor reads each cell and writes an entry in `where`: the value, with its row and column. The picture below does this for the same grid.

<figure data-figure="record"></figure>

An entry that leads from a value to what you know about it is a hash map, a structure that finds an entry by its key in about one step. Here the values are exactly `0` to `n² - 1`. So a plain array works too, with the value as the index. The Python code uses a hash map, and the other three use an array.

A call now looks up one entry and tries four places around that cell. For `adjacent_sum`, the steps are one up, down, left and right. For `diagonal_sum`, each step moves one row and one column. Nothing else differs, so both methods share one helper.

The picture below makes the two calls about 8 again. Watch the bottom edge: three of the eight places around 8 don't exist.

<figure data-figure="around"></figure>

### Why it is correct

Each value appears once, so its entry names the only cell it can mean. The four steps reach exactly the four places the method asks for. The check keeps a place only if its row and its column are both from `0` to `n - 1`.

### The edge that is easy to forget

A place can fall off any of the four sides. Checking only that the row and column are less than `n` misses the top and the left, where the index is `-1`. In Python that is not an error: index `-1` means the last item. The picture below runs that mistake on the test `corner-trap`.

<figure data-figure="wrap"></figure>

It returns 14, and the right answer is 2. In Java the same mistake stops the program. In C++ it reads memory that isn't yours.

### Cost

The constructor visits each cell once, so it takes O(n²) time. A call does one lookup and at most four additions, so it takes O(1) time, whatever the size of the grid. The entries take O(n²) space, one for each cell.

On a 10 by 10 grid with 200 calls, both ways are fast. The difference grows with the grid: a search gets longer, and a lookup doesn't.

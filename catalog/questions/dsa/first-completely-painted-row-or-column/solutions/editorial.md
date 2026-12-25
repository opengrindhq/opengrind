## Check the touched row and column after each paint

A row or a column can fill up at any moment, and the list jumps all over the grid. So we need a way to notice the moment it happens.

The simplest way is to paint as told and look. The list gives values, not cells, so first we read the grid once. We write down the row and column of every value in a hash map, a store that finds a value's entry in one lookup.

<figure data-figure="places"></figure>

Now go through the list. Paint the value's cell, then check its row and its column for an unpainted cell. If either has none, return the index.

Call a row or a column a **line**, and call it full when all its cells are painted. We check only two lines, because no other line gained paint. The picture below runs this on the second example. Watch for a line with no orange cell.

<figure data-figure="scan"></figure>

It is correct, because a line can only become full when its last cell is painted, and we check it right then.

But look at column 1. It is checked at index 1, again at index 2 and again at index 3. Each check starts from nothing.

There are `mn` cells to paint, and one check reads at most `m + n` cells. The time is O(mn(m + n)). A check stops at the first unpainted cell, so it is often shorter. On a grid with 25,000 columns, though, a nearly full row is a long read. The space is O(mn).

## Count down to a full line

We don't need to know which cells of a line are unpainted, only how many. That is one number, and a paint lowers it by 1.

So keep a count of unpainted cells for every line. A row starts at `n`, because it has one cell in each column. A column starts at `m`. Each paint takes 1 off its row's count and 1 off its column's. When either reaches 0, return the index.

<figure data-figure="count"></figure>

A check that read up to `m + n` cells is now two subtractions.

### Why it is correct

Every value appears once in the list, so no cell is painted twice. Each count therefore drops exactly once for each cell of its line. It reaches 0 when the last one is painted, never before and never later.

We go through the list in order and stop at the first 0, so no earlier index works. There is always an answer, because by the end of the list every line is full.

### The near misses

- **Starting a column at `n`.** On a square grid nobody notices. The picture below runs `trap-column-target`, where a column has 3 cells and a row has 2.

<figure data-figure="wrong-count"></figure>

- **Watching only the rows.** On `trap-column-first`, column 0 is full at index 1 and row 0 at index 2. The rows alone give 2, and the answer is 1.

A grid with one row needs no special case. Each column there has a single cell, so the first paint fills one and the answer is 0.

### Cost

Reading the grid visits each cell once, and each paint does constant work, so the time is O(mn). The counts need only `m + n` numbers, but the hash map still holds an entry for every cell. So the space stays O(mn): this approach saves time, not space.

## Store each island's shape relative to its first cell

Finding the islands is the easy part. The hard part is telling whether two of them have the same shape, because every island sits at different rows and columns.

The simplest way is to compare every pair of islands, sliding one onto the other. A 500 by 500 grid can hold 125,000 islands of one cell each. That makes about 8 billion pairs.

### Give each shape one name

Sliding an island changes every row and column in it. But it never changes how far apart its cells are.

So pick one cell of each island and measure the others from it. We use the first cell: the one a row by row scan meets first. Two copies of a shape have the same first cell, because sliding keeps the order of the cells.

The picture below does this for the three islands of the last example. Watch the small board on the right, where each island is redrawn from its first cell. The first and last islands are far apart in the grid, yet they fill the same cells there.

<figure data-figure="slide"></figure>

Now each island becomes a list of offsets. An offset says how far down and how far across a cell is from the first one. We keep the lists in a set, a collection that holds each item once. The size of the set is the answer, and no pair of islands is ever compared.

### Work out the offsets

Scan the grid. Land not seen yet is the first cell of a new island. Follow the land from there, up, down, left and right, with a stack of cells still to visit. This walk is called a flood fill.

For each cell taken off the stack, subtract the first cell's row and column. The picture below does one cell at a time. Watch the offset `(1, -1)`: the minus means the cell lies to the left of the first one.

<figure data-figure="offsets"></figure>

When the stack is empty, sort the offsets and look the list up in the set. After sorting, the list depends only on which cells the island has, not on the order the walk took.

### Why it's correct

Copies of a shape have matching first cells, so their offsets are equal. The other way round, take two islands with equal offsets. Slide one until the first cells meet, and every other cell lines up too. So two lists are equal exactly when the shapes are.

Turning or flipping an island changes its offsets, unless the result looks the same as before. So a turned copy counts as new, as the question asks.

Two shortcuts break this:

- **Storing real positions.** On `same-shape-twice`, `[[1, 1, 0, 1, 1]]`, the two islands match, but their columns differ. The count is 2, and the answer is 1.
- **Comparing sizes.** On the last example all three islands have 3 cells. The count is 1, and the answer is 2.

### Cost

For `n` rows and `m` columns, the walk visits each land cell once and checks its four sides. That is O(n·m). Sorting adds a log factor, because one island can hold every cell. The time is O(n·m log(n·m)).

Space is O(n·m), for the `seen` table, the stack and the offsets kept.

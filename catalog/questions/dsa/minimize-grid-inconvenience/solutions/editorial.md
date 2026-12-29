## Try every empty cell

One new center has to help every badly placed cell at once. You can see which cells are badly placed, but not which spot serves them all.

The simplest way is to try them all. Turn an empty cell into a center, measure the whole grid again, and write down the largest distance. Then turn it back, and try the next one.

The picture below does this on the fourth example. It starts with the cell that is farthest from any center now.

<figure data-figure="every-place"></figure>

Converting the farthest cell leaves 4. A spot nearer the middle leaves 3. On `far-corner-trap`, a 4 by 4 grid with one center in a corner, always picking the farthest cell returns 3. The answer is 2.

Trying every cell is correct, but slow. A 300 by 300 grid has up to 89,999 empty cells, and each one means measuring 90,000 cells again. That is O(n⁴) time and O(n²) space.

## Search the answer with a square of far cells

### Measure once

First we need every cell's distance to its nearest center, for the grid as it is. Put all the centers in one queue, at distance 0. Take cells off the front. Any of the eight cells around it that has no distance yet gets one more, and joins the back.

This is a breadth-first search with many starts, or multi-source BFS. The picture below runs it on the fourth example.

<figure data-figure="rings"></figure>

The largest distance, 5, is what we get by converting nothing.

### Turn the question round

Finding the best spot is hard. Checking a guess is easy: can one new center bring every cell within `limit`?

Only the cells farther than `limit` need help. Call them the far cells. The new center must be within `limit` of every one of them, by rows and by columns.

Take the rows alone. Only the first and last far rows matter. A center that reaches both also reaches every row between them. So it must sit from `last far row - limit` to `first far row + limit`. The columns work the same way.

In the picture below, watch how a smaller guess makes more red cells and leaves less room. It tries 2, then 4, then 3.

<figure data-figure="guess"></figure>

The green block for 3 is the block we found by trying every cell. This time nothing was measured again.

A guess is quick to check. A row has a far cell when its largest distance is over `limit`, so we store the largest distance of each row and each column once. We cut the block off at the grid's edges.

The code also counts the empty cells in the block, with a prefix table (stored counts from the top-left corner). The count is only a safeguard. An old center in the block would be within `limit` of the far cells, and then they wouldn't be far. So every cell in the block is empty.

### Pick the guesses

A spot that brings every cell within 3 also brings them within 4. So once a guess works, every larger one works. Once a guess fails, every smaller one fails.

That lets us guess the middle and drop one side each time, which is binary search on the answer. The picture below shows what each of the three guesses settled.

<figure data-figure="halving"></figure>

### Traps

A cell at exactly `limit` is close enough. Counting it as far returns 2 on `scattered`, where the answer is 1.

Distance here is the larger gap, so a diagonal step costs 1. A search that moves only up, down, left and right returns 2 on `center-single`, where the answer is 1.

### Cost

The search from the centers takes each cell once and looks at the cells around it. The row and column maxima and the prefix table also take O(n²). Each guess scans `n` rows and `n` columns, and there are about log n guesses. The total is O(n²) time and O(n²) space.

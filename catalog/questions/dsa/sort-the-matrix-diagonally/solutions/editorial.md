## Group by diagonal difference, sort each, write back

The grid is stored in rows, but the values we must sort lie along slanted lines. The hard part is knowing which cells belong together.

The plain way never finds that out. Compare each cell with the one a step down and to the right, and swap the two if they are out of order. Go over the whole grid again and again until nothing moves. On a long diagonal a value may move up only one place per pass. So this can take about `min(m, n)` passes, or O(m · n · min(m, n)) time. Sorting a whole diagonal at once is quicker, if we can collect it.

### One number names each diagonal

A step down a diagonal goes from `(r, c)` to `(r + 1, c + 1)`. Both numbers grow by 1, so `r - c` doesn't change. Step onto the next diagonal and `r - c` changes by 1. So `r - c` is the same for all cells of one diagonal, and different for any other.

That makes it a good key, the name we look a list up by. Go through the grid once, and add each value to the list for its `r - c`. The picture below does this for the first example. Watch the longest diagonal: its three cells are far apart in row order, yet all give 0.

<figure data-figure="collect"></figure>

This is a hash map from `r - c` to a list. The number can be negative, which is fine for a hash map key.

### Sort each list on its own

Diagonals don't affect each other, so each list can be sorted alone. We sort from largest to smallest. The smallest value is then last, and taking the last item off a list is quick.

<figure data-figure="order-lists"></figure>

The Java code sorts smallest first instead, and keeps a position in each list. The cells get the same values.

### Hand the values back

Go through the grid row by row again. Each cell works out its `r - c`, and takes the smallest value left in that list. No search is needed.

<figure data-figure="hand-out"></figure>

### Why it's correct

A list holds exactly the values of one diagonal, so no value changes diagonal. Row by row, we always reach the upper cell of a diagonal before the lower ones. The upper cell therefore takes a value no larger than the later ones.

The near miss is `r + c`. That sum stays the same going down and to the **left**, so it groups the diagonals that lean the other way. The picture below tries it on a small grid.

<figure data-figure="wrong-way"></figure>

### Cost

Filling the lists and handing the values back each visit every cell once, for O(m · n). A diagonal has at most `min(m, n)` cells, so sorting all the lists takes O(m · n · log(min(m, n))) time. That is the total.

The lists hold every value once, so the extra space is O(m · n).

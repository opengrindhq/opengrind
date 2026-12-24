## Scan out from each empty cell

A bomb's kills depend on where the walls are. So you can't just count the enemies in its row and its column: some of them are safe behind a wall.

The simplest way is to set off a bomb on every empty cell. Walk out from it in the four directions and count the enemies you pass. Stop at a wall or the edge. Keep the most kills.

The picture below does this on the first example. Rows and columns count from zero. Watch the blue cells, the ones each blast reaches.

<figure data-figure="each-bomb"></figure>

This is correct, because every possible bomb is tried. But look at the two bombs in the bottom row. Both walk that whole row, and both count the same two enemies in it.

On an open grid, one bomb's walk covers up to `m + n` cells. So the time is O(m n (m + n)). At 500 by 500 that is up to about 250 million cells. Only a few numbers are kept, so the space is O(1).

## Count each stretch once

Cut every row at its walls. The pieces between walls are stretches. A blast along the row reaches its whole stretch and nothing beyond it, wherever in the stretch the bomb sits.

So all the cells of a stretch share one count. Work it out once, and write it in every cell. Watch the grid on the right fill, one stretch at a time.

<figure data-figure="row-stretches"></figure>

The count starts again from zero after each wall. Without that, enemies behind a wall leak into the next stretch. On test `wall-blocks`, the row `E W 0 E`, that mistake returns 2, and the answer is 1.

### The columns work the same way

Up and down, a blast also stops only at a wall or the edge. So do the same walk down each column, into a second grid of counts.

<figure data-figure="column-stretches"></figure>

### Add the two counts

Now one bomb needs no walking. Its kills are its row count plus its column count. The last picture reads the two grids for each cell and keeps the largest sum.

<figure data-figure="add-two"></figure>

No enemy is counted twice. A bomb's row and column cross only at the bomb itself, and that cell is empty.

That is also why the last pass must skip enemy cells. An enemy sits in its own row stretch and its own column stretch, so it would count itself twice. On test `no-empty` that mistake returns 2, and the answer is 0.

### Cost

The row pass looks at each cell a fixed number of times, and so does the column pass. The last pass reads each cell once. So the time is O(m n).

The two grids of counts hold one number per cell each, so the space is O(m n). You can cut that to O(n) by counting a stretch only when the scan enters it. Keep one count for the current row stretch, and one for each column.

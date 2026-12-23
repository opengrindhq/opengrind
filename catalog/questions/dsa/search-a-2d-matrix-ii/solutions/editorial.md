## Check every cell

The grid is sorted two ways, but it isn't one sorted list. In the first example, row 0 ends at 14 and row 1 starts again at 4. So we can't tell at once where 11 should be.

The simplest way is to look at every cell, and stop when one matches. The picture below does that on the first example, one row a step.

<figure data-figure="scan"></figure>

It needs 14 looks to reach 11. It is correct for any grid, because no cell is skipped. A missing target costs `m * n` looks, so this is O(m * n) time and O(1) space. That is at most 90,000 looks here, which is fast enough. But it never uses the sorted order.

## Binary search each row

Each row is sorted, so we can search a row by its middle. If the middle is too small, it and everything before it are out. If it is too big, it and everything after it are out. Repeat on what is left of the row. This is binary search.

The picture below runs one in each row. Watch how much each look crosses out, and how every new row starts from nothing.

<figure data-figure="each-row"></figure>

That is 9 looks instead of 14. A row of `n` cells takes about log₂(n) looks, and there are `m` rows. So this is O(m log n) time and O(1) space.

It still wastes something. The look at 14 in row 0 already told us about the 20, 21 and 30 below it, because columns are sorted too.

## Walk from the top right corner

We want one look to rule out a whole row or a whole column. That depends on which cell we look at. The picture below tries two corners.

<figure data-figure="corners"></figure>

At the top right corner, values never rise going left and never fall going down. So either answer helps:

- **Too big:** everything below is at least as big, so the whole column is out. Move left.
- **Too small:** everything to the left is at most as big, so the whole row is out. Move down.

What is left is a smaller grid, and we are standing on its top right corner again. So the same step repeats. This is often called the staircase search.

The picture below runs it on the first example. Watch the crossed-out cells: the next cell is always the top right of what remains.

<figure data-figure="walk"></figure>

That took 6 looks. The next picture looks for 12, which isn't in the grid. The walk ends when it steps off the bottom or past the left edge. By then every cell is crossed out.

<figure data-figure="missing"></figure>

### Why nothing is missed

Each look drops only cells that can't be the target. If the target is in the grid, it stays in the part not crossed out until a look lands on it. Equal values don't break this. A line is dropped only when all of it is strictly too big or strictly too small.

Two slips break it:

- **Moving the wrong way.** On `middle-hit` the target is 14 and the corner holds 12, too small. Moving left meets only smaller values, and the walk returns false.
- **Starting at the top left.** A value that is too small there could mean right or down, so there is no safe move. The bottom left corner does work, with the directions swapped.

### Cost

Each look drops one row or one column, and there are `m + n` of them. Dropping every row, or every column, already empties the grid. So the walk takes at most `m + n - 1` looks. A 300 by 300 grid needs at most 599. That is O(m + n) time. Only a row and a column are stored, so it is O(1) space.

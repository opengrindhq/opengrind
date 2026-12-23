## Check every cell

The target could be in any cell, and nothing tells us which one. The simplest way is to look at them all, and stop when one matches.

The picture below looks for 12 in a grid of three rows and three columns. Each look rules out one cell.

<figure data-figure="scan"></figure>

This is correct for any grid, because no cell is skipped. When the target is missing, it looks at all `m * n` cells. That is O(m * n) time and O(1) space. The question asks for O(log(m * n)), so each look must rule out far more than one cell.

## Binary search over the flat grid

The scan ignores the order. The first rule says each row is sorted. The second says each row starts above where the last one ended.

So lay the rows end to end, and the whole grid is one sorted list. The picture below does that, and checks the two joins.

<figure data-figure="one-list"></figure>

We can search a sorted list by looking at its middle. A middle that is too small rules out itself and everything before it. One that is too big rules out itself and everything after it. Then we do the same with what is left. This is binary search.

The list is never built. Every row fills `n` places, so position `mid` is in row `mid / n`, rounded down. Its column is the remainder, `mid % n`.

The picture below looks for 12 again. Watch the first look: it crosses out a whole row and part of the next. The search doesn't care where one row ends.

<figure data-figure="halve"></figure>

The scan needed six looks to reach 12. This took three.

When the target is missing, the range from `lo` to `hi` shrinks until it is empty. The picture below looks for 10 in another grid. It would sit between 9 and 12, but it isn't there.

<figure data-figure="missing"></figure>

### Why nothing is missed

Each look drops only cells that can't hold the target. They are the middle itself, which didn't match, and the side where every value is too small or too big. So if the target is in the grid, it stays between `lo` and `hi` until a look lands on it.

Two slips break this:

- **Dividing by the number of rows.** A row holds `n` cells, so `n` is the divisor. On a square grid the mistake doesn't show. On `one-column-hit`, with four rows and one column, it reads outside the grid.
- **Picking the row with `target < row's last value`.** A target equal to that last value moves on to the next row and is never found. On `trap-row-end`, 6 is the last value of the first row, and this returns false.

### Cost

Each look leaves at most half of the positions, so there are about log₂(m * n) looks. A full 100 by 100 grid has 10,000 cells and needs at most 14. Each look is constant work, so this is O(log(m * n)) time. Only a few numbers are stored, so it is O(1) space.

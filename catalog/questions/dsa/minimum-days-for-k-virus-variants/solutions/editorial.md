## Count every cell, day by day

The best meeting cell is often an empty one, and the grid has no end. So where do we look, and on which day?

First, we don't need to spread anything. After `days` days, a variant is in every cell at most `days` steps from its start. The steps between two cells are the difference in `x` plus the difference in `y`. This is called the Manhattan distance.

So a cell's variants on a day are the starts within that distance. Take the days in order, and count for every cell. Stop when some cell reaches `k`.

We only need the cells of the smallest box that holds every start. A cell outside it can move to the box's edge and get no further from any start.

The picture below runs this on the fourth example, where `k` is 4. Watch the last day: none of the cells that reach 4 is a start.

<figure data-figure="count-cells"></figure>

This is correct, but the box can be 20,001 cells wide and as tall. That is 400 million cells for a single day, and the answer can be thousands of days away. The time is O(D × W × H × n) for `D` days and a `W` by `H` box. The counts take O(W × H) space.

Two things are wasted: most cells, and most days.

## Binary search on days with a cell check

### Fewer cells

A variant's reach is a diamond, and it is hard to see where slanted sides cross. So move every cell to a new spot: `u = x + y` across and `v = x - y` down.

<figure data-figure="turn-grid"></figure>

The diamond is now a square. It covers `u` and `v` up to `days` away from its start's own. Half of the spots are not cells, though. `u` and `v` differ by `2y`, so a real cell has both even or both odd.

Now take some starts that could share a cell. Their squares must overlap, and the overlap is a box. In the picture below, watch the blue and orange sides, which set the box's first corner.

<figure data-figure="first-corner"></figure>

The first corner has the lowest `u` and `v` in the box. Its `u` is the largest starting `u` in the group, minus `days`. Its `v` is the largest starting `v`, minus `days`. Each comes from one start, maybe two different ones. So trying every pair of starts finds the corner of every group, and we never list the groups.

If the corner is not a cell, try one spot across and one spot down. Either one is a cell. If neither is inside the box, the box is that single spot, and the group shares no cell on this day.

For each cell we try, we count the starts within `days` steps, so a wrong guess does no harm. That is at most 30 × 30 × 3 = 2,700 cells a day, however large the grid.

Taking overlapping squares as enough, without finding a real cell in them, is the usual mistake. On `square-corners`, four starts form a two by two block. Their squares meet on day 1, but only between cells. The answer is 2.

### Fewer days

Variants never leave a cell. So once a day works, every later day works too. The days split into "too soon" and "works", and we want the first that works. Try the middle day, and drop the half that can't hold the answer. This is binary search on the answer.

Two starts are at most 40,000 steps apart, so day 40,000 always works. The code starts with days 0 to 80,000, which is more than enough. The picture below runs it on the same example.

<figure data-figure="halve-days"></figure>

A day that works stays in the range, because it may be the first. A day that fails is dropped with everything before it.

### Cost

One day tries 3n² cells and counts `n` starts for each, so it takes O(n³) time. The search tries about 17 days, which is log R for a range of `R` days. In total that is O(n³ log R) time. Only the `u` and `v` of each start are stored, so it is O(n) space.

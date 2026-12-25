## Check each water cell

A water cell may have land on every side, near and far. Only its nearest land counts, and we don't know which one that is.

The simplest way is to measure them all. The distance between two cells is the rows between them plus the columns between them. For each water cell, work out its distance to every land cell and keep the smallest. The answer is the largest of those.

The picture below runs this on the fourth example, which has two land cells. Watch the row at the bottom: only its smaller number goes into the grid.

<figure data-figure="every-land"></figure>

This is correct, because every pair is measured. But a 100 by 100 grid that is half land has 5,000 water cells and 5,000 land cells. That makes 25 million pairs. With `n` rows, the time is O(n⁴). The lists of cells take O(n²) space.

### A shortcut that fails

It is tempting to look for land only along a cell's own row and column. The picture below tries it on the second example.

<figure data-figure="only-straight"></figure>

The farthest cell sees no land at all, so the shortcut never counts it. Land on a diagonal is real land, and here it is the nearest.

## Spread from all land cells at once

The brute force starts from the water, and every water cell repeats the work. Start from the land instead.

Picture every land cell sending out a ripple at the same moment. Each ripple moves one step at a time, up, down, left and right. **The first ripple to reach a water cell comes from its nearest land**, because a farther one needs more steps. So one spread gives every cell its distance.

A queue keeps the cells in the right order. All the land cells go in first, at distance 0. Take the front cell off, and look at its four neighbours. Each one not reached yet gets one more step and joins the back.

The picture below runs this on the same grid. Watch the colours in the queue: all the 1s wait ahead of the 2s, and the 2s ahead of the 3.

<figure data-figure="spread"></figure>

Each water cell was filled once. The brute force had to measure every one of them against both land cells.

This is a breadth-first search with many starting cells, often called multi-source BFS.

### Why it's correct

On an open grid, the fewest steps between two cells is exactly their distance: walk the rows, then the columns. The queue hands out cells in order of distance, so nearer cells always spread first. When a cell gets its number, no shorter way is left to find. The number never changes again.

All the land must start together. Spreading from one land cell alone on `two-corner-lands` counts 8 steps to the opposite corner, though that corner is land too. The answer is 4.

A grid that is all land or all water has no answer. Check for both before the spread, and return `-1`. Without that check, `lone-water-cell` returns 0.

### Cost

Each of the n² cells joins the queue once and looks at four neighbours. That is O(n²) time. The queue and the grid of distances each hold n² entries, so it is O(n²) space.

## Search the whole grid from the source

The grid has a million million cells, and at most 200 of them are blocked. The walls are few, but the space to search is huge.

Start with the plain way. Keep a queue, a line where cells join at the back and leave from the front. It starts with the source. Take the front cell off, and add each neighbour that is open and not seen yet. This is breadth-first search.

If the target comes off the queue, the answer is `true`. If the queue runs dry first, the answer is `false`.

The picture below runs it on the third example, where the target is right beside the source. Watch how the blue cells spread.

<figure data-figure="spread"></figure>

### Cost

The answer is always right, because the search visits every cell it can reach. But the time and space are both O(cells reachable). Say nothing is blocked and the target is 1,000 steps away. The search sees about 2 million cells first. If the target is walled in, the search goes through almost the whole grid.

## Search outward from both ends, capped by the wall count

Turn the question around. When is the answer `false`? Only when walls separate the two ends. Then at least one end is inside a closed area, shut in by at most 200 walls. So ask how big a closed area can be.

The picture below puts four walls where they close in the most.

<figure data-figure="most-room"></figure>

Away from the corner, the walls must close more sides, so they hold less. A slanted ring of 200 walls in the open holds only 4,901 cells. In the corner, 200 walls hold 199 + 198 + … + 1 = 19,900.

That gives the search a place to stop. Once it has seen 20,000 cells, it can't be in a closed area.

So a search now ends in one of three ways:

- It takes the target off the queue. The answer is `true`.
- The queue runs dry. This end is closed in, and the answer is `false`.
- It has seen 20,000 cells. This end is in the open.

The picture below shows the second way, on the fourth example. Watch the queue and the count of cells seen.

<figure data-figure="closed-in"></figure>

### Why one search is not enough

The third way tells us about the source only. The target may still be closed in. The picture below keeps the same walls and swaps the two ends.

<figure data-figure="both-ends"></figure>

So when the first search passes the limit, run the same search from the target.

If both pass the limit, the answer is `true`, even though neither search met the other. To separate two areas, walls must close at least one of them in. Neither of these areas is closed in, so they are the same area.

### Three traps

Stopping after the first search returns `true` on test `target-in-pocket`. The answer is `false`.

The edges of the grid count as walls too. A search that forgets them walks off the grid, around the walls and back. It returns `true` on test `pocket-of-three`, where the answer is `false`.

A limit that is too small is wrong as well. A square ring of 200 walls holds 2,401 cells, so 2,500 looks safe. But test `diamond-pocket` is the slanted ring with 4,901 cells. The search passes 2,500, calls that area open, and returns `true`. The answer is `false`.

### Cost

Call the number of blocked cells `m`. A closed area holds at most `m × (m - 1) / 2` cells, so a limit of about m² / 2 is enough. Each of the two searches sees at most about that many cells and tries four neighbours for each. That is O(m²) time and O(m²) space, and the size of the grid no longer matters. With `m` at most 200, the code fixes the limit at 20,000.

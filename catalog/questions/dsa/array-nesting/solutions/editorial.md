## Walk from every position

A set is easy to write out once you pick a start. The hard part is that any start might give the largest one.

So try them all. From each position, follow the values and remember every position passed. Stop when the next one was passed already. Keep the largest set.

The picture below does this on the fourth example, `nums = [2, 3, 0, 4, 1, 5]`. Each arrow goes from a position to the position its value names. Watch the grid: each start fills one cell for every step it walks.

<figure data-figure="every-start"></figure>

The answer is right, because every start is tried. But starts 0 and 2 walk the same positions, and so do 1, 3 and 4. The six starts take 14 steps between them.

When all `n` positions sit on one loop, every start walks all of it. That is O(n²) time. For 100,000 values it means 10 billion steps, which is too slow. The set of passed positions takes O(n) space.

## Walk each loop once

Why do the walks overlap so exactly? Look at the arrows. Each position has one arrow out, to the position its value names. No value repeats, so each position also has only one arrow in.

<figure data-figure="loops"></figure>

Two paths would need two arrows into the same position to join. That never happens, so the list is a few separate loops. The set for any start is the whole loop that start is on. **Every start on a loop gives the same set, so one walk per loop is enough.**

To walk a loop, mark each position you pass and count it. The picture below steps through every walk. Watch where each one ends: its arrow leads back to the position where it began.

<figure data-figure="close-loop"></figure>

To avoid walking a loop twice, look at the marks before starting. A marked start is on a loop already counted, so skip it. This is called visited marking: the marks say which positions are done.

The next picture goes through the starts in order, with the same grid as before.

<figure data-figure="skip-marked"></figure>

Now only six cells are filled, one for each position. The other three rows are skipped.

### Why it's correct

A walk begins only at an unmarked position, so nothing on its loop is marked yet. The first marked position it reaches must be its own start. So the count is the size of the whole loop. Every position is either walked or skipped because its loop was counted, so no loop is missed.

### Where near-misses break

Walking only from position 0 measures one loop, and the largest may be another. On `nums = [0, 1, 2, 4, 5, 3]` it returns 1, but the answer is 3.

Stopping when the value drops below the position cuts a loop short. On `nums = [2, 0, 1]` it returns 2, but the answer is 3.

### Cost

Each position is marked once and walked once, and looking at each start adds one more check. That is O(n) time. The marks take O(n) space.

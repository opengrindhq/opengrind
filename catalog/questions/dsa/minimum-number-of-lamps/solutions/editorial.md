## One walk along the row

A lamp lights up to three cells, so an extra lamp should waste none of its light. But where it stands decides what is left dark, and that decides where the next lamp should go.

The slow way is to try every set of free cells and keep the smallest set that lights the row. Each free cell is in or out, so `k` free cells give `2^k` sets. Fifty free cells already give over a thousand trillion.

We don't need to try sets. First mark every cell the given lamps light. Then take the first dark cell from the left. Some extra lamp must light it, and only a few places can. The picture below compares them.

<figure data-figure="choice"></figure>

Everything to the left is lit, so only the cells to the right still matter. The lamp on the cell after the dark one lights every one of those that the other choices would light. So it is never worse. Taking the best choice now, and never undoing it, is called a greedy algorithm.

We never have to ask whether that cell is free. If it held a given lamp, our cell would not be dark. The code checks anyway, and does no harm.

Now walk along the row once. At a lit cell, do nothing. At a dark cell, add a lamp on the cell after it and mark what it lights. Watch the red cells: each one costs a lamp.

<figure data-figure="walk"></figure>

### Why no plan uses fewer

The lamp for a red cell also lights the next two cells, if the row has them. So the next red cell is at least three further on. One lamp lights cells at most two apart, so it can never light two red cells. No given lamp lights a red cell either. So every plan needs an extra lamp for each one, and we used exactly that many.

### The end of the row

The last cell has no cell after it. If it is dark, its lamp stands on the cell itself. This is also what happens when `s` is a single dot.

<figure data-figure="row-end"></figure>

### Two near misses

Putting the lamp on the dark cell itself feels natural. It lights that cell, but it reaches one cell less to the right. The picture below runs it on the row from the walk.

<figure data-figure="on-the-cell"></figure>

Putting the lamp on the cell before is worse still. The dark cell is then the last one it lights, and the rest of its light falls on cells that were lit already. Three free cells show it.

<figure data-figure="before-it"></figure>

### Cost

Let `n` be the length of the row. One pass marks what the given lamps light, and one walk adds the extra lamps. Each lamp marks at most three cells, so this is O(n) time. The marks take one flag for each cell, which is O(n) space.

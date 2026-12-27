## Breadth-first search, skipping the cell just left

It is easy to see a loop in a grid. It is harder to say what a loop looks like to code that can only see one cell and its four neighbours.

One way is to try every path from every cell and see whether it returns to its start. That works, but in a block of one letter the number of paths explodes as the block grows. We want to visit each cell once.

So search from a cell, and mark each cell as it is reached. Meeting a marked cell again sounds like a loop. The picture below tries that rule on two cells in a row.

<figure data-figure="false-alarm"></figure>

It reports a loop where there is none. The marked cell was only the one we had just left. So each cell must remember the cell it was reached from, called its parent, and ignore that one neighbour.

With that fixed, a marked neighbour does mean a loop. **Every marked cell already has one way in from the start. A link that isn't the one back to the parent is a second way.** Two ways to the same cell make a loop.

The picture below runs this on the fourth example. The search is breadth-first: cells wait in a queue, and the one that has waited longest goes next. The line of `m` cells ends with no loop. Then watch the blue links go down both sides of the ring, until one side meets a cell the other has marked.

<figure data-figure="two-ways-in"></figure>

One search covers one piece of linked cells. A grid can have many pieces, so scan every cell and start a search from each one with no mark. The marks stay between searches, so no piece is searched twice. The picture below scans the first example.

<figure data-figure="every-piece"></figure>

### Why it's correct

A search never reports a false loop. When it reports a loop, two different routes lead from its start to one cell, and those routes together contain a loop.

It never misses one either. The links it uses to reach new cells form a tree: one way in to each cell, and no loop. So a piece with a loop has at least one more link. The search looks along every link of the piece, so it finds that one.

We never have to count to four. Two cells can only step back and forth, and three cells in a grid can't close up. So the smallest loop is a two by two block, with four cells.

Looking only for such a block is a tempting shortcut. It fails on `ring-around-one`, where eight cells go round a different letter and no block of four matches.

### Cost

Each cell joins the queue at most once, and we look at its four neighbours. For `m` rows and `n` columns, that is O(m × n) time. The marks take one entry a cell, and the queue never holds more than the whole grid. So the space is O(m × n) too.

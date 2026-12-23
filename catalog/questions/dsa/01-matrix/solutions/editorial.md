## Search outward from each cell

Every 1 has a nearest 0, but you don't know which 0 it is or which way it lies.

The simplest way is to go and look, one cell at a time. Check the cells one step away, then two steps away, and so on. Stop at the first layer that holds a 0. The number of that layer is the answer, because every closer layer held none.

The picture below does this on the first example, one cell per step. Rows and columns count from zero. Watch how many cells each search looks at.

<figure data-figure="each-cell"></figure>

This is correct, but each search forgets what the last one learned. Even here, three searches look at 10 cells between them, in a grid of four. In a row of 10,000 cells with its only 0 at the far end, almost every search walks thousands of cells.

There are m × n cells, and one search can cover all m × n of them. So the time is O((m·n)²). One search at a time is kept, along with the answers, so the space is O(m·n).

## Spread outward from every zero at once

Turn the search around. The 0s already know their answer, so let the numbers spread out from them.

Which 0 should start? Suppose we pick only one. The picture below does that on test `two-zeros-trap`, a row with a 0 at each end. The first numbers are right, then they grow too big.

<figure data-figure="one-zero"></figure>

A cell needs its nearest 0, and that can be any of them. So all of them must start together.

Keep a queue, a line where cells join at the back and leave from the front. Put every 0 in it with 0 steps. Take the front cell off. Each neighbour that has no number yet is one step further, so give it one more and add it at the back. Searching outward in this order is called breadth-first search. With many starts, it is multi-source breadth-first search.

The picture below runs it on the third example. Watch the colours in the queue: orange, then blue, then pink, never mixed.

<figure data-figure="spread"></figure>

### Why the first number is the right one

The queue starts with only 0-step cells. Taking off a cell with d steps adds cells with d + 1 steps at the back. So cells leave the queue in order of distance.

The first cell to reach a neighbour is therefore as close to a 0 as any cell that could reach it. A later one can match that number, but never beat it. That is why a cell is never changed once it has a number.

Give the number when a cell joins the queue, not when it leaves. Otherwise two neighbours could each add the same cell.

### Why one pass over the grid isn't enough

It is tempting to skip the queue. Go through the grid once from the top left, and give each 1 one more than the smaller of the cells above and to its left. On test `corner-zero-trap`, the only 0 is at the right end of the middle row. The top left cell is filled in before that 0 is seen, so it never gets its answer, 3.

### Cost

Each cell joins the queue once, and checks four neighbours when it leaves. So the time is O(m·n). The grid of steps and the queue each hold at most m × n cells, so the space is O(m·n).

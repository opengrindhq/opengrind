## Try every route

The trip has two legs with different rules. The empty drone may go any way. The loaded drone may only go down or right. Neither leg changes the other, so we can find the fewest steps for each and add them.

But we can't see which route is shortest, since obstacles can force a long way round. The simplest way is to walk every route. A shortest route never enters the same cell twice, so we only walk routes that don't repeat a cell.

The picture below does this on the fourth example. Each step is one finished route.

<figure data-figure="every-route"></figure>

It is correct, because no useful route is skipped. But look at how alike the routes are. They walk the same cells again and again.

On an open 6 by 6 grid there are already over a million routes from corner to corner. Each cell offers up to three ways on, so the time can grow like O(3^(NM)). The space is O(NM), for the cells on the current route.

Look at the last three routes too. All the loaded ones had the same length. We will use that.

## Search the first leg, sweep the second

**First leg.** We don't need every route to a cell, only the fewest steps to it. So count outward from S. Cells next to S are 1 step away. Their new neighbours are 2 steps away, and so on.

To do that, keep the cells that still have to be looked at in a queue, a line where the first in is the first out. Take the front cell. Each open neighbour without a number gets one step more, and joins the back.

The picture below shows it. Watch the numbers grow away from S.

<figure data-figure="count-outward"></figure>

Cells are taken in order of their step count. So the first number a cell gets is its smallest, and each cell is looked at once. This is breadth-first search.

If P never gets a number, no route leads to it, and the answer is -1.

**Second leg.** A loaded drone can't go up or left, so it can never take back a step. The picture below compares two of its routes.

<figure data-figure="same-length"></figure>

Each route makes exactly the steps down and right that separate P from D. So the length is fixed: the row gap plus the column gap. Only one question is left: is any route open?

To answer it, sweep the cells row by row, starting at P. A cell can be reached if it isn't an obstacle, and the cell above it or the cell on its left can be reached. Both were checked earlier in the sweep, so one look at each is enough.

<figure data-figure="sweep-loaded"></figure>

If D can't be reached, return -1. If it can, add the two legs. Here that is 5 + 4 = 9. Reusing the answers of earlier cells like this is dynamic programming.

### Two ways to get it wrong

The first is to use the four-way search for both legs. On `detour-trap` the picture below shows what happens.

<figure data-figure="four-way-mistake"></figure>

The second is to add the gaps without the sweep. On `blocked-second-leg` a wall runs between P and D. The gaps still give an answer of 4, but no route exists, so it must be -1.

### Cost

The search looks at each cell once and checks four neighbours. The sweep looks at each cell at most once. That is O(NM) time. The step counts, the queue and the reached cells take O(NM) space.

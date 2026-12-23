## Raise the water one level at a time

There are far too many routes to try them all, and we don't know which one opens first.

But checking one time is easy. Fix `t`, then walk from the start through the cells of height `t` or less. If the walk reaches the finish, `t` is enough. So try 0, 1, 2 and so on, and return the first time that works.

The picture below does this on a 3 by 3 grid that we use for the rest of this page. Watch the row of counts under it.

<figure data-figure="raise-level"></figure>

The walks at times 4 and 5 cover the same two cells as the walk before them. They learn nothing new.

There are n² cells and up to n² times, and each time can walk the whole grid. That is O(n⁴) time and O(n²) space. With `n = 50` it means about six million cell visits, so it still finishes. We can do much better by not starting over.

## Cheapest route by the highest cell

Think about one route. You can use it once its tallest cell is open, and not before. So **a route costs the height of its tallest cell**. We want the route where that is smallest.

It is tempting to add the heights up instead. The picture below shows where that leads.

<figure data-figure="lowest-total"></figure>

So the time to reach a cell is the larger of two numbers: the time we reached the cell before it, and its own height. This time never goes down along a route.

That gives a safe order. Keep the cells we could step to next, each with its time, and always take the earliest. Any other way to that cell passes through a cell that is still waiting. That one is no earlier, so the time is final.

<figure data-figure="earliest-first"></figure>

This is Dijkstra's algorithm with "larger of" in place of "plus". A min-heap, which always hands back its smallest item, holds the waiting cells.

Each cell is taken once and looks at four neighbours. The heap adds a log factor, so this is O(n² log n) time and O(n²) space.

## Open cells in order and join neighbours

Now follow the water instead of a route. Every height from 0 to n² − 1 appears exactly once, so exactly one cell opens at each time.

**An open cell never closes, so two cells that are joined stay joined.** We never need to walk again. When a cell opens, join it to the open cells beside it. The answer is the time when the start and the finish are first in one group.

In the picture below, watch the two groups grow, one at each corner.

<figure data-figure="open-in-order"></figure>

To track the groups, give each cell a parent. A cell that is its own parent is the root, and it names its group. To find a cell's group, follow parents up to the root. To join two groups, point one root at the other. This is called union-find.

Going through the times needs no sort. One pass over the grid writes down where each height is, in `where`.

### Why it's correct

After opening the cell of height `t`, the joins link exactly the open cells you can walk between. So the start and the finish share a group exactly when a way through is open. We check after every cell, so the first time it holds is the least.

### Near misses

- **Taking the route with the fewest moves** returns 7 on `fewest-steps-trap`, but the answer is 6. Several routes tie on moves there, and the first one found climbs to 7. Counting moves says nothing about how tall the cells are.
- **Adding up the heights** returns 7 on `lowest-total-trap`, the grid in the pictures. The answer is 6.
- **Checking before the new cell is joined** misses the cell that completes the route, so the answer comes out late or never.

### Cost

Each cell opens once and joins at most four neighbours. Each join follows parents up to two roots. On the way, the code points each cell it passes at its grandparent, so later walks are shorter. This is called path halving. The total is O(n² log n) at worst, and close to O(n²) in practice. The arrays take O(n²) space.

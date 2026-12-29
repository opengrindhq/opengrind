## Take the cheapest cell first

A route may go up and left as well as down and right. So the cheapest way into a cell can come from any side, and no fixed order of rows works out every cell in turn.

Trying every route would be correct. But even a small grid has a huge number of routes, and this one can be 300 by 300.

It is enough to know one number for each cell: the least total to reach it. The question is which cell to work out next.

### The first idea: the order we reach them

Breadth-first search takes cells in the order they are reached. Give each new neighbour a total: the total so far plus the neighbour's own cost. Then keep it.

The picture below runs this on a grid of four cells. Watch which waiting cell goes first, and what total the finish gets.

<figure data-figure="reached-first"></figure>

The search went through the 9, because that cell was reached first. It returns 11 where the answer is 3. Arriving first says how few cells a route has, not how cheap it is.

### Take the smallest total instead

**Costs are never negative, so a route's total never goes down as it gets longer.** Look at the waiting cell with the smallest total. No other waiting cell can lead to a cheaper way in. So its total is final, and it is safe to go on from there.

The picture below repeats this on the fourth example. The cell taken is green, and the cells waiting are blue. Watch the route go up to get around the 8.

<figure data-figure="smallest-total"></figure>

The code stops when the finish is taken. One cell was still waiting with 15, and we never needed it.

This is Dijkstra's algorithm on a grid, where a move costs whatever the cell you enter costs. The waiting cells are kept in a priority queue, also called a min-heap. It always hands back its smallest item.

### Why it's correct

Suppose we take a cell with total `t`. Any other route to it must leave the final cells at some point. The first cell it enters there is a waiting one, with a total of `t` or more. The rest of the route adds zero or more. So no other route beats `t`.

In this question a total never even needs a second try. Every way into a cell adds the same cost, its own. So the first neighbour to be taken, the cheapest one, already gives the best total. The code still compares with `total < best`, as the usual form of the algorithm does. You need that comparison when the cost belongs to the move, not to the cell.

### Near misses

- **Moving only right and down.** Filling the grid row by row, from above and from the left, returns 15 on `up-and-over`. The answer is 11, by a route that goes up.
- **Leaving out the start.** The start is a visited cell, so its total begins at its own cost, not at 0. On `two-by-one` that mistake returns 6, but the answer is 10.

### Cost

Let N be the number of cells, `rows × cols`. Each cell is taken once and looks at four neighbours. Adding to the heap or taking from it costs O(log N). That makes O(N log N) time. The totals and the heap take O(N) space.

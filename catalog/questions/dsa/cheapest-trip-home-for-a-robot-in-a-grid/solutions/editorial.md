## Take the cheapest cell first

Many routes lead home, and each one pays different prices along the way. We don't know in advance which route is cheapest.

One way is to treat the grid as a map of cells. Each move to a neighbour has a price. We keep the cheapest known cost to reach each cell, starting with 0 at the start.

Then we repeat one step. Take the waiting cell with the smallest cost. Each neighbour can now be reached for that cost plus the price of the row or column entered.

No price is negative. So once no waiting cell is cheaper, no later route can reach this cell for less, and its cost is final. This is Dijkstra's algorithm, and a heap hands us the cheapest waiting cell.

The picture below runs it on the first example. Watch how many cells turn orange before home is taken.

<figure data-figure="cheapest-cell"></figure>

It is correct, but it took 10 of the 12 cells for one short trip. With `m` rows and `n` columns there are `m × n` cells. That is O(m·n·log(m·n)) time and O(m·n) space. A grid of 100,000 by 100,000 has 10 billion cells, far too many.

## Add the cost of every line entered

The search treats every cell as different. But a price belongs to a whole row or a whole column. Entering row 1 costs the same in any column.

So stop asking which cells the route visits. Ask which rows and columns it has to enter. The picture below uses the second example and draws three routes. Compare the prices each one pays.

<figure data-figure="three-routes"></figure>

The two straight routes visit different cells, yet they pay the same five prices. Only the order changes. The detour pays those five and two more.

This means there is nothing to search. Walk straight to the home row, then straight to the home column. Add each price as you enter its row or column.

The next picture takes that walk. Look at the crossed-out prices: the robot starts on those lines, so it never enters them.

<figure data-figure="walk-home"></figure>

### Why nothing is cheaper

A move changes the row or the column by one, so the robot can't jump over a line. Every route must enter each line after the start, up to and including home. That gives a cost no route can go below.

The straight walk enters each of those lines once and no others, so it costs exactly that much. A detour enters extra lines, and their prices are zero or more.

### What goes wrong

- **Paying for the start lines.** In the test `start-row-trap`, the only row costs 100, but the robot is already in it. The answer is 3, not 105.
- **Assuming home is down and to the right.** In the second example home is up and to the left. A loop that only counts upward never runs, and returns 0 instead of 23.

### Cost

The walk makes at most `m - 1` moves between rows and `n - 1` between columns. Each takes constant work, so this is O(m + n) time. We store only a position and a total, so it is O(1) space.

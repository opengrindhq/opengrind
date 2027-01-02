## Give every route its own list of cells

Finding the shortest route is a familiar task. Finding the longest is harder, because a route can't use a cell twice, and every choice uses up cells that a later move may need.

So we can't say "the longest route to this cell is the longest route to a neighbour, plus one move". That neighbour's longest route may already pass through this cell.

The grid is small, though: rows and columns add up to at most 12. So we can follow every route and keep the longest.

Each route must know which cells it has used. The simplest way is to carry them as a list. From the last cell, try the four neighbours. For each one that is open and not in the list, copy the list, add the cell, and go on from there. At the destination, the number of moves is the length of the list minus one.

In the picture below, each step follows one more route to the destination. Compare the first route with the last.

<figure data-figure="every-route"></figure>

It is correct, but every move copies the whole list and searches it. With `k` open cells, that is up to `k` cells of work each time. Every cell on the current route holds its own list, so the space is O(k²).

## Share one grid of marks and free each cell on the way back

The search follows one route at a time. So all the routes can share one grid of marks, as long as the marks show only the cells of the current route.

That gives two rules. Mark a cell when the route enters it. Free it once all its ways on have been tried, just before stepping back.

Following one way to its end before trying the next is called depth-first search. Undoing a choice on the way back is called backtracking.

The picture below steps through the same grid. Watch the cell at row 0, column 2. It is a dead end the first time, and part of the longest route the second time.

<figure data-figure="mark-and-free"></figure>

### Why the marks must come off

A mark means "on this route now", not "seen before". The next picture leaves out the line that frees a cell. The dead end at row 0, column 2 stays marked, so the longest route is refused its third cell. The code returns 3, and the answer is 5.

<figure data-figure="never-freed"></figure>

### Why nothing is missed

Every simple path begins at the source, and at each cell we try every move the rules allow. A move is refused only when it leaves the grid, hits a blocked cell, or lands on this route's own cells. So every simple path is followed, and the longest is among them.

A route also ends at the destination. Walking on could only bring it back there, and that would visit the destination twice.

Check the source before the search. The search looks at a cell before stepping onto it, and it never steps onto the source. On the test `blocked-source`, leaving out that check returns 2, not -1.

Keep `best` at -1 until a route arrives. Then a grid with no route gives the right answer by itself.

### Cost

A cell has at most three ways on, because the route came in through the fourth side. With `k` open cells, the time is O(n × m + 3^k) in the worst case.

Real routes soon run into the edge or into themselves. On a 6 × 6 grid with every cell open, from corner to corner, the search enters a cell about 18 million times. It follows 1,262,816 routes to the destination.

The marks take O(n × m) space. The recursion is at most `k` calls deep, which fits inside that.

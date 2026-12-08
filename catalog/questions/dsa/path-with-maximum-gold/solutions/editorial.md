## Give each route its own visited set

From each gold cell, explore every route. Keep a set of the cells used so far, and at each step pass on a new copy of that set with the new cell added. A route never steps into a cell that is already in its set, or into a cell with no gold. Keep the best total over all routes.

This is correct. Because every route has its own set, no route can affect another. But every step copies a set, so the work is more than the number of routes. Space is O(g) per route, where g is the number of gold cells.

## Mark a cell on the way in, unmark it on the way out

Use one grid of visited flags. From a cell, mark it, try its four neighbours that hold gold and are not marked, and take the best of those walks. Then unmark the cell before returning, because other routes may pass through it. Add the cell's own gold to that best value.

Take `grid = [[1, 0, 3], [0, 4, 0], [2, 6, 5]]`. Start at the 4 in the middle. Mark it, then look at its neighbours: only the 6 below holds gold. Mark the 6 and look at its neighbours. The 2 on the left leads nowhere else, so that walk gives 2. The 5 on the right leads nowhere else, so that walk gives 5. The better one is 5, so the walk from the 6 is 6 + 5 = 11. Unmark the 6 and the 4 gets 4 + 11 = 15. The other gold cells, the 1 and the 3, touch no other gold, so they give 1 and 3. The answer is 15.

The search explores each simple route over the gold cells, and there are at most 25 gold cells, so the routes stay few. Space is O(m × n) for the flags, plus the depth of the search, which is at most 25.

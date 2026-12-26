## Cheapest first with a heap

The route with the fewest steps may not be the cheapest, because sideways steps are free. A route's cost is the number of steps it takes up or down.

A plain breadth-first search counts every step the same. The picture below runs that idea on the third example, a single row. Watch the count: it goes up at every red cell, and the answer is 0.

<figure data-figure="count-every-step"></figure>

We could try every route and keep the cheapest. That is correct, but an open grid has far too many. Even with only right and down steps, a 20 by 20 grid has over 35 billion routes.

So give each cell one number instead: the least cost found to reach it. The start costs 0. A sideways step keeps the cost, and a step up or down adds 1.

Which cost can we trust first? The lowest one still waiting. Every other route has to leave from a waiting cell, and no step lowers a cost. So nothing found later can beat it.

A min-heap hands back the lowest cost each time. Take that cell out, lower its neighbours' costs where this way is cheaper, and repeat. This is Dijkstra's algorithm. The picture below runs it on a grid where the route must go down and come back up.

<figure data-figure="cheapest-first"></figure>

There are N × M cells, and each heap operation takes up to log(NM) work. That is O(NM log(NM)) time and O(NM) space.

## A line that stays in cost order

The heap can sort any costs. Ours are only 0 and 1, so sorting is more than we need.

Say the cheapest waiting cell costs d, and we take it:

- **A neighbour reached sideways costs d.** Nothing waiting is cheaper, so it joins the front.
- **A neighbour above or below costs d + 1.** Nothing waiting costs more, so it joins the back.

The line stays in order with no sorting. A line you can add to at both ends is a double-ended queue, or deque. The whole search is called 0-1 BFS: a breadth-first search where each step costs 0 or 1.

The picture below runs it on the same grid. Watch the colours in the line: orange always stands in front of pink.

<figure data-figure="two-ends"></figure>

### Why it's correct

The line never holds more than two costs, d and d + 1, with the lower one in front. So cells come off cheapest first, just as they left the heap, and the same reason makes each cost final.

The order is what makes this safe. If free steps joined the back, a cell at cost 2 could come off before one at cost 1. A search that then fixes each cost on arrival can fix one too high.

Two checks finish it. If the start is blocked, return -1 before searching. Test `start-blocked` catches a search that skips this: it returns 1. If the destination was never reached, its cost was never set, so return -1.

Steps up and to the left matter too. On `detour-up`, a search that never steps up can't reach the destination. On `wall-with-gap`, one that never steps left can't.

### Cost

Each cell joins the line once. A step up or down changes the row by one, so the costs in one row are all even or all odd. A cell first given d + 1 can't drop to d later.

Each cell checks four neighbours when it comes off. So the time is O(NM), and the log factor is gone. The costs and the line take O(NM) space, the same as before.

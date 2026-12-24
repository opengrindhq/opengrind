## Try every path

There may be several food cells and many ways to each. The food that looks nearest may be behind an obstacle, and the first route we find may be a long one.

The simplest way is to try every route. From the start, step to a neighbour, then to one of its neighbours, and so on. Mark each cell of the current route as used, so the route never crosses itself. A route ends at food or where no neighbour is left. On the way back, free each cell, because another route may need it. Keep the fewest moves that reached food.

The picture below does this on the fourth example. Each way down the tree is one route.

<figure data-figure="every-route"></figure>

It is correct, because no route is skipped. But this small grid has six cells we can enter, and the tree enters a cell 11 times. Up to four ways lead on from every cell, so the time can grow like O(4^(m × n)). The marks and the current route take O(m × n) space.

## Breadth-first search from the start

Most of that work enters the same cells again. It is tempting to enter each cell once and stop at the first food. The picture below tries that on the test `long-way-first`. The walk goes as deep as it can before it tries another way, which is called depth-first search.

<figure data-figure="first-found"></figure>

It returned 6, but the answer is 4. Entering each cell once is a good idea. The order was wrong.

So visit cells in order of distance: everything one move away, then everything two moves away. Then the first food we come to is the nearest.

A queue keeps that order. It is a line where cells join at the back and leave from the front. It begins with the start cell, numbered 0. Take the front cell off. Each neighbour that has no number and is not an obstacle gets one more, and joins the back. This is called breadth-first search.

The picture below runs it on the fourth example again. Watch both food cells. The top one is still waiting with a 3 when the other comes off with a 2.

<figure data-figure="layers"></figure>

### Why the first food off is the nearest

Taking off a cell numbered `k` only adds cells numbered `k + 1`, and they go to the back. So cells leave the queue in order of their numbers, and those numbers never go down.

A cell gets its number from the first neighbour that comes off. No neighbour has a smaller number, so no later one could give it a better route. When food comes off, every cell still waiting is at least as far away.

### When no food can be reached

Then the queue runs empty before any food comes off. In the second example, the start comes off first. Its only neighbour is an obstacle, so nothing joins. Every cell the start can reach has come off by then, so the answer is -1.

### Traps

- **Walking straight at the food.** On `detour-around-wall`, every route first moves away from the food. A walk that only steps closer gives up, but the answer is 6.
- **Numbering a cell when it leaves the queue.** Number it when it joins. Otherwise two neighbours can both add it, and the same work is done again.

### Cost

Each cell joins the queue at most once, and checks four neighbours when it leaves. There are m × n cells, so the time is O(m × n). The numbers and the queue take O(m × n) space.

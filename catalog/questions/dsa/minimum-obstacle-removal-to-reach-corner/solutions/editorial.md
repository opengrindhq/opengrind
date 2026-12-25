## Scan for the cheapest cell

The route with the fewest steps may not cross the fewest walls. A long way round over open ground can be free. So we count walls, not steps.

Give every cell a cost: the fewest walls knocked down to stand on it. The start costs 0. Stepping onto open ground adds 0, and stepping onto a wall adds 1.

Which cost can we trust first? The lowest one among the cells we haven't finished. Every other unfinished cell costs at least as much, and no step ever lowers a cost. So no route found later can beat it.

That gives a simple method. Read every cell to find the cheapest unfinished one. Finish it, then lower its neighbours' costs where this way is cheaper. Repeat until every cell is finished. This is Dijkstra's algorithm, with a full scan in place of a heap.

The picture below runs it on a small grid of three rows and two columns. Watch how each step reads all six cells to finish just one.

<figure data-figure="scan"></figure>

It is correct, but slow. There are m × n cells, and each one needs a scan of all m × n. That is O((m × n)²) time, and O(m × n) space for the costs. With 100,000 cells it is about 10 billion looks.

## Zero-one search with a double-ended queue (0-1 BFS)

We want the cheapest waiting cell without searching for it. Could a plain queue hand it to us?

The picture below tries that on the first example. Every new cell joins the back. Watch the colours in the queue: a pink cell, at cost 2, soon stands in front of an orange one, at cost 1.

<figure data-figure="plain-queue"></figure>

It returns 2, and the answer is 1. The queue keeps cells in the order they were found, not in order of cost.

Now look at what one step can add. Say the cheapest waiting cell costs d, and we take it:

- **An open neighbour costs d.** Nothing waiting is cheaper, so it joins the front.
- **A wall costs d + 1.** Nothing waiting is dearer, so it joins the back.

The line stays in order of cost with no sorting. A line you can add to at both ends is a double-ended queue, or deque. This search is called 0-1 BFS: a breadth-first search where each step costs 0 or 1.

The picture below runs it on the same grid. Watch the line: orange always stands in front of pink.

<figure data-figure="open-first"></figure>

### Why it's correct

The line never holds more than two costs, d and d + 1, with the lower one in front. So cells come off in order of cost, just as the scan finished them.

A cell's first cost is also its last. Every way into a cell adds the same amount, its own 0 or 1. The first neighbour to reach it is the cheapest one, because it came off first. A later neighbour can only tie or do worse.

That is why the order matters. With a plain queue, the first neighbour to arrive may be a dear one. Test `first-visit-trap` catches a plain queue that fixes each cost on arrival: it returns 1, and the answer is 0.

The other near-miss is to allow only right and down. On test `zigzag-corridor` the free route has to go left, and that shortcut returns 1 instead of 0.

### Cost

Each cell joins the line once and checks four neighbours when it comes off. So the time is O(m × n). The costs and the line take O(m × n) space.

## Check every cell, round after round

The cheapest route can wind any way it likes, up and left included. So you can't fill the grid once from the top left and be done.

Look at each move by its cost. Following a cell's arrow is free. Any other move changes that arrow, and costs 1. A cheapest route has no reason to visit a cell twice, so it never needs two directions from one cell. The answer is then the cheapest total over all routes to the end.

The simplest way is to keep the cheapest cost found so far for each cell. Go over the whole grid and try every move out of every cell that has a cost. Lower a neighbour's cost when the move makes it cheaper. Repeat until a round changes nothing. This is the Bellman-Ford method.

It is correct: when no move lowers a cost, every cost is final. But each round reads the costs from the round before, so a cost travels only one cell per round. Test `large-snake` is one free route winding through 99 rows, about 9,900 cells long, so it needs about as many rounds.

There can be m·n rounds over m·n cells, so the time is O((m·n)²). Two copies of the costs take O(m·n) space.

## Free moves first (0-1 BFS)

We want to handle each cell once, when its cost is already the cheapest. For that, cells must come off the waiting line in order of cost.

A plain queue doesn't do it. Cells join at the back, by a free move or a paid one. The picture below tries that. Watch the first two cells that join: the one at cost 1 stands in front of the one at cost 0.

<figure data-figure="plain-queue"></figure>

It returns 2, and the answer is 1. Test `trap-fewer-hops-higher-cost` catches the same mistake.

Now look at what a move can add. Say we take off a cell at cost d, the cheapest one waiting:

- **A free move gives cost d.** Nothing waiting is cheaper, so it can join the front.
- **A paid move gives cost d + 1.** Nothing waiting is dearer, so it can join the back.

That keeps the line in order of cost with no sorting. A line you can add to at both ends is a double-ended queue, or deque. This search is called 0-1 BFS, a breadth-first search where each move costs 0 or 1.

The picture below runs it on the same grid. Watch the colours in the line: the cheaper one is always in front.

<figure data-figure="free-first"></figure>

### Why it's correct

The line never holds more than two costs, d and d + 1. The front is always the cheapest. No move lowers a cost, so nothing found later can beat the entry at the front. The first time a cell comes off, its cost is final. When that cell is the end, we can stop.

A cell can still get cheaper while it waits. In the picture, the end is first found at cost 2, then drops to 1. So don't fix a cost when the cell is first reached. On this grid, a search that does that returns 2.

The old entry stays in the line. It does no harm: by the time it comes off, its cell has already passed on a lower cost.

The other near-miss is to allow only right and down. On test `trap-requires-left-up` the free route goes up, and that shortcut returns 1 instead of 0.

### Cost

A cell joins the line at most twice: when it is first found, and once more if that was a paid move and a free one beats it. Each time it comes off, it checks four neighbours. So the time is O(m·n). The costs and the line take O(m·n) space.

Dijkstra's algorithm gives the same answer. It keeps the cells in order with a heap, which adds a log factor. Here two ends are enough.

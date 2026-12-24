## Lower each water level until nothing changes

In a single row of columns, water over a spot is held by the tallest wall on each side. On a grid that rule fails, because water can go round a wall.

The picture below looks at one cell of the fourth example, first along straight lines and then along a way that turns.

<figure data-figure="way-out"></figure>

So take any way out of a cell, from side to side until the edge. Water leaves that way once it rises over the tallest cell on it. **The water level of a cell is the lowest such height over all its ways out.** A cell taller than its neighbours' water stays dry, and its level is its own height.

There are far too many ways out to try them all. But a level depends only on the four levels around it: it is the lowest of them, or the cell's own height if that is taller.

So start every inner level far too high, and apply that rule to every inner cell. Repeat until a whole pass changes nothing. In the picture below, watch the 2 on the right-hand side.

<figure data-figure="settle"></figure>

Levels only come down, and never below the true level, so they settle on the right answer. The trouble is the wait. Against the order we walk, a low level travels one cell per pass, so a long winding pool needs very many passes. That is O((m × n)²) time at worst, and O(m × n) space for the levels.

## Flood inward from the lowest border cell

The passes are wasted because we compute levels before the levels beside them are ready. Is there an order where each level is right the first time?

The edge cells are ready from the start: each one's level is its own height. They surround everything else, so water inside must cross one of them to leave. **The lowest cell of that ring is where the water next to it gets out first.**

So keep every reached cell waiting, each with its level. Always take the lowest one and look at its new neighbours:

- A neighbour lower than that level fills up to it.
- A taller neighbour stays dry, and its level is its own height.

Either way the neighbour's level is the larger of the two numbers. It joins the waiting cells at that level, and the ring closes in by one cell.

The picture below runs this on the same grid. Blue cells are waiting. Watch the level rise from 3 to 6 once the left pool is done.

<figure data-figure="flood"></figure>

The steps show only the moments when a new cell is reached. Taking a waiting cell with no new neighbour changes nothing.

To get the lowest waiting cell quickly, keep them in a min-heap, which always hands back its smallest item. This is Dijkstra's algorithm, where a route costs its tallest cell and not its total.

### Why it's correct

The waiting cells always surround the cells not reached yet. When we take the lowest, at level `L`, every way out of its new neighbour crosses some waiting cell. All of those are at `L` or higher, so no way out is lower than `L`. The way through the cell we took costs exactly `L`, unless the neighbour itself is taller. So its level is final, and we never visit it again.

### Near misses

- **Treating each row on its own** returns 4 on `row-drain-trap`, but the answer is 0. The water runs off through the rows above and below.
- **Looking only along straight lines** returns 15 on `rays-trap`, but the answer is 1. The low way out has turns in it.
- **Putting a cell back at its own height, not its water level,** loses water. In the fourth example it returns 6, not 9: the floor of a full cell is taken for its surface.

### Cost

Each cell enters the heap once and leaves it once, and looks at four neighbours. The heap adds a log factor, so this is O(m × n × log(m × n)) time. The heap and the seen marks take O(m × n) space.

JavaScript has no built-in heap. Its code keeps one bucket of cells for each height up to the tallest, and empties the buckets from low to high. That needs no log factor, but it adds one bucket per height to the time and the space.

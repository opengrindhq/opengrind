## Walk every route

A room that is close may open late, and a longer way round may be quicker. On top of that, the cost of a step depends on how many steps came before it.

The simplest way is to try every route. Before each step, wait for the next room to open. Then add 1 or 2 seconds, whichever comes next. Keep the earliest second at which any route reaches the last room.

No route needs to enter a room twice. A loop on a grid always has an even number of steps, so it brings you back later with the same next cost. Waiting in the room instead is just as good.

The picture below runs this on the fourth example. Watch for one room showing up in two places.

<figure data-figure="every-route"></figure>

This is correct, because it tries everything. But the number of routes multiplies with every row and column. A route has up to three ways on from each room, so the time is up to O(3^(n·m)). The space is O(n·m) for the rooms on the current route.

## Earliest arrival by room and next step kind

Look at the two orange circles. Both are row 1, col 1, reached at second 5 and at second 8. From both, the next step costs 1. The first route can do whatever the second does, or do it sooner, because it is allowed to wait.

So **for one room and one next cost, only the earliest arrival matters.** We keep one number for each such pair.

Which arrival is safe to call final? The smallest one still waiting. Every other route has to continue from an arrival that is at least as late, and steps only add time.

So take the smallest, then work out when we can be in each neighbour:

- The step starts at the later of two seconds: now, and when the neighbour opens.
- We arrive 1 or 2 seconds after that. The next step has the other cost.

The picture below does this on the same example. The two lower grids hold the arrivals, one grid for each next cost.

<figure data-figure="earliest-first"></figure>

This is Dijkstra's algorithm, where the cost of a move includes the wait. A min-heap, which always hands back its smallest item, holds the waiting arrivals. The code marks the next cost as `parity`: 0 when the next step costs 1, and 1 when it costs 2.

### Half of the numbers are never used

In the lower grids, no room ever got a number in both. The picture below shows why.

<figure data-figure="one-kind"></figure>

So one number per room would be enough here. The code keeps the pair because it needs no such proof, and it still works when the rule changes. With diagonal steps, for example, one room could be reached with either next cost.

### Near misses

- **Adding the step first, then waiting** returns 10 on the third example, but the answer is 12. The step can't start until the room opens.
- **Ignoring when rooms open** returns 3 on `door-closed-trap`, but the answer is 27.
- **Keeping the first route to reach a room, in order of steps** returns 1005 on `spread-values`, but the answer is 8. A longer route avoids the room that opens at 1000.

### Cost

There are two numbers for each room, and each is taken from the heap once and looks at four neighbours. A heap operation takes O(log(n·m)). That makes O(n·m·log(n·m)) time, and O(n·m) space for the numbers and the heap.

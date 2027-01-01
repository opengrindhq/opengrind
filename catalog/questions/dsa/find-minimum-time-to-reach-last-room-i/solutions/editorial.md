## Walk every route

The nearest way to a room may be closed for a long time. A longer way round can get you there sooner. So counting steps is not enough.

The simplest way is to try every route. Before each step, wait for the next room to open, then add 1 second for the step. Keep the earliest second at which any route reaches the last room.

No route needs to enter a room twice. Coming back only makes you later, and you could have waited there instead.

The picture below runs this on the second example. Watch for one room showing up in two places.

<figure data-figure="every-route"></figure>

This is correct, because it tries everything. But the number of routes multiplies with every row and column. A route has up to three ways on from each room, so the time is up to O(3^(nm)). The space is O(nm) for the rooms on the current route.

## Earliest arrival first

Look at the two orange circles. Both are row 1, column 1, reached at second 2 and at second 7. The first route can do anything the second one does, because it is allowed to wait.

So **for each room, only the earliest arrival matters.** We keep one number per room.

Which number is safe to call final? The smallest one among the rooms still waiting their turn. Any other route has to go through one of those rooms, so it is already at least as late. Steps and waits only add time.

So take the room with the smallest number, and work out when we can be in each neighbour:

- The step starts at the later of two seconds: now, and when the neighbour opens.
- We arrive 1 second after that.

The picture below does this on the first example. The table shows the sum for each neighbour. Watch which room is taken next: it is always the blue one with the smallest number.

<figure data-figure="earliest-first"></figure>

This is Dijkstra's algorithm, where the cost of a move includes the wait. A min-heap, which always hands back its smallest item, holds the waiting rooms.

### Each room gets its number once

In the picture, no number ever changes after it replaces ∞. Every way into a room has the same opening second and the same 1-second step. So the first neighbour we take, the earliest one, gives the room its best number.

The code still compares before it writes. That check also turns away later arrivals, and it is needed when steps can cost different amounts.

### Near misses

Adding the step first and waiting afterwards looks almost the same. The picture below runs it on `step-after-wait`, a grid where both ways are closed at first.

<figure data-figure="step-too-soon"></figure>

The step can't overlap the wait, so the sum is `max(now, opens) + 1`, not `max(now + 1, opens)`.

Two more mistakes:

- **Taking rooms in the order they were found,** and keeping the first number each one gets, returns 703 on `wide-gaps`. The answer is 5. A room that opens at second 700 gets its turn too soon.
- **Stepping only right and down** returns 52 on `long-way-round`. The answer is 10, by a route that goes back up.

### Cost

There are `n × m` rooms. Each one is taken from the heap at most once and looks at up to four neighbours. A heap operation takes O(log(nm)). That makes O(nm log(nm)) time, and O(nm) space for the numbers and the heap.

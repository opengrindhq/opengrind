## Pattern

Shortest path over a few key points, always settling the cheapest one left. This is Dijkstra's algorithm, with a walk between every pair of points and a few one-way roads.

## Key insight

Only the start, the goal and the ends of the roads matter. Among the points not yet settled, the smallest cost is final, because no walk or ride costs less than 0.

## Questions that lead there

1. Show `question`. What does walking straight to the goal cost here? Could a road make it cheaper?
2. You could walk through any point on the grid. Show `stops` up to the stop with no road. What did that stop gain?
3. Show the straight walk. So which points are worth stopping at? Now show the green points.
4. Suppose you know a cost for one of these points. Which other costs can you work out from it?
5. Go through the points in list order and repeat until nothing falls. Show `sweep`, then step through it. Why did one sweep fall short?
6. Which point could you work from and never need to come back to?
7. Look at the smallest cost not yet settled. Could a route through another unsettled point lower it?
8. What do you do once that point is settled? Show `settle`, then step through it.
9. In `settle`, why did `(12, 2)` fall before its turn came, and not after?
10. What happens to a road that costs more than walking?

## Traps

- **Riding at most one road.** Ask: "After one ride, could another road help?" Let them run `two-hops`.
- **Riding a road backwards.** Ask: "Which end of this road can you get on at?" Let them run `one-way-trap`.
- **Always riding a road that starts here.** Ask: "What if the ride costs more than the walk?" Let them run `pricey-road`.
- **Walking only from the start, and not between roads.** Ask: "How do you get from the end of one road to the start of the next?" Let them run `two-hops`.

## Prerequisites

- Manhattan distance: the gap across plus the gap up.
- A loop that finds the smallest item in a list.
- A graph: points joined by edges, where each edge has a cost.

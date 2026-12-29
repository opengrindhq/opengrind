## Pattern

Dijkstra's shortest path on a grid, where a move costs whatever the cell you enter costs.

## Key insight

Costs are never negative, so a route's total never goes down as it gets longer. The waiting cell with the smallest total can't be reached more cheaply, so its total is final.

## Questions that lead there

1. Show `question`. What does the tinted route cost? Which cells does it pay for?
2. If you could only move right and down, in what order would you fill in the totals? Why does that order break when you can also go up?
3. What one number do you want to know for each cell?
4. Suppose we take cells in the order we reach them, and each keeps its first total. Show `reached-first`, then step through it.
5. Which cell went too early there? Which one should have gone first?
6. Of all the waiting cells, which total can you call final? Could a route through another waiting cell still beat it?
7. Show `smallest-total`, then step through it. Before each step, ask which cell comes next.
8. Why can we stop when the finish is taken, with a cell still waiting?
9. What would break if a cost could be negative?
10. What do you keep the waiting cells in, so that the smallest is quick to find?

## Traps

- **Taking cells in the order they were reached.** Ask: "Two routes reach the finish in the same number of moves. Do they cost the same?" Let them run `detour-trap`.
- **Moving only right and down.** Ask: "Can the cheapest route ever go up?" Let them run `up-and-over`.
- **Leaving out the start.** Ask: "What have you paid before your first move?" Let them run `two-by-one`.

## Prerequisites

- Walking a grid by its four neighbours, with bounds checks.
- Breadth-first search.
- A min-heap, which hands back its smallest item.

## Pattern

Cells open one at a time and never close. Join each new cell to its open neighbours with union-find, and watch for the start and the finish to share a group.

## Key insight

A route is usable once its tallest cell is open. Open cells stay open, so groups only ever grow. The answer is the height of the cell that first puts the start and the finish in one group.

## Questions that lead there

1. Show `question`. Which cells can you be in at this time? Can you get from the start to the finish yet?
2. If someone gives you a time, how would you check whether it is enough?
3. How would you find the least time with that check? Show `raise-level`, then step through it.
4. Which walks in the row at the bottom taught us nothing new?
5. Take one route. Which of its cells decides when you can use it? Show `lowest-total`, then step through it.
6. So how do you work out the time to reach a cell from the cell before it? Which waiting cell is safe to take next? Show `earliest-first`, then step through it.
7. Now forget routes and watch the cells open, lowest first. Does an open cell ever close? What does that say about two cells that are joined?
8. When do you have your answer? Show `open-in-order`, then step through it.
9. How can you tell quickly whether two cells are in the same group?

## Traps

- **Taking the route with the fewest moves.** Ask whether two routes of the same length can climb to different heights. Let them run `fewest-steps-trap`.
- **Adding up the heights.** Ask what decides the wait, the total or the tallest cell. Let them run `lowest-total-trap`.
- **Forgetting that the start has to open.** Ask when you can be in the start cell if it is the tallest. Let them run `reversed-three`.
- **Checking before joining.** Ask which cell completes the route, and whether it is in the group yet. Let them run `example-1`.

## Prerequisites

- Walking a grid by its four neighbours, with bounds checks.
- Breadth-first search, and a heap for the second approach.
- Union-find: finding a group's root and joining two groups.

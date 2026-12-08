## Pattern

A shortest-path search where the state is more than the position: here the position and how much of a budget has been spent.

## Key insight

Each cell can be reached with different amounts of the budget already spent. Two arrivals are not equal, so a search must keep the state as a pair. A shortest route never needs more removals than the number of cells strictly between the corners, so the budget can be capped there.

## Questions that lead there

1. With no obstacles, what does a breadth-first search find? What changes when obstacles can be removed?
2. If two routes reach the same cell, must they have spent the same removals?
3. Which of those routes can still finish, and which may be dead ends?
4. What is the most removals a shortest route could ever need?
5. How many states is that, for a 40 by 40 grid?

## Traps

- **Visiting each cell once.** Ask whether a later arrival with more removals left can finish when the first arrival cannot. Let them run `visited-cell-trap`.
- **Capping the removals one too low.** Ask how many cells lie strictly between the corners in a 2 by 2 grid. Let them run `two-by-two-cap`.

## Prerequisites

- Breadth-first search with a queue, and why the first arrival at the goal is the shortest.
- Turning a 2D grid into flat indices.
- Why a state can be marked visited once it is first queued.

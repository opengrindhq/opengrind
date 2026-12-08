## Pattern

Explore every path through a small grid, and step back out of each dead end so the next path starts clean.

## Key insight

A route is a list of choices. Each choice is an open neighbor not used earlier on this route. Undoing a choice when the walk returns is what lets the other routes use the same cells.

## Questions that lead there

1. From the start cell, how many moves are there to try, and which of them are allowed?
2. Can a route step back onto a cell it has already used?
3. After a dead end, what must be true about the cells the route passed through?
4. Does a route ever need to go up or left to get past a wall?
5. How do you record a route, and what do you do before you try the next move?

## Traps

- **Only moving down or right.** Ask: "Can a route ever need to go back up to get past a wall?" Let them run `needs-up`.
- **Never freeing a cell.** Ask: "After one route ends, is the cell it used still free?" Let them run `open-three`.
- **Starting in a blocked cell.** Ask what happens when the first cell is zero. Let them run `start-blocked`.

## Prerequisites

- Recursion, and how a call returns to its caller.
- A two-dimensional grid and its neighbors.
- The idea of a search that tries options and undoes them.

## Pattern

Mark the cells of a grid from both ends, then count by diagonal, because every right-or-down route crosses each diagonal once.

## Key insight

After the same number of moves, every route is on the same diagonal. If only one cell there is on a route, every route goes through it, so flipping it cuts them all.

## Questions that lead there

1. Show `question`. Which cells could you flip to stop the blue route? Which are you not allowed to flip?
2. How would you find a flip that works with no cleverness at all? Show `every-flip`, then step through it.
3. How many searches is that for 100,000 cells?
4. Does changing a 0 to a 1 ever help?
5. When is a cell on some route? What must be true on the way in, and on the way out?
6. Which two cells can a route enter a cell from? Show `from-the-start`, then step through it.
7. What does it mean if the finish says false here?
8. Now go backwards from the finish. Show `both-ways`, then step through it. Why is each orange cell on no route?
9. What does one move do to row + column? So where can a route be after 2 moves?
10. What if only one route cell is there? Show `one-per-diagonal`, then step through it.
11. If a diagonal has two route cells, why is flipping one of them not enough?

## Traps

- **Counting every 1 on a diagonal.** Ask whether a route really uses each of them. Let them run `unreachable-ones-decoy`.
- **Marking from the start only.** Ask: "The start can get here. Can it get out again?" Let them run `dead-ends-beside-the-route`.
- **Counting the corners' diagonals.** Each corner is alone on its diagonal, but it can't be flipped. Let them run `full-two-by-two`.
- **Counting routes in place of cells.** Several routes can still share one cell. Let them run `two-routes-one-cell`.
- **Forgetting the grid with no route.** Then no diagonal has exactly one route cell, and the code returns false. Let them run `row-with-gap`.

## Prerequisites

- Walking a grid by row and column.
- Filling a grid of answers from neighbours already filled.

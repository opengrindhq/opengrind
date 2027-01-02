## Pattern

Shortest path by breadth-first search, where a position is a cell and a direction, not only a cell.

## Key insight

Every move costs 1, so the first time the search reaches a position is the cheapest way there. Flat and upright at the same cell are two different positions.

## Questions that lead there

1. Show `question`. If I tell you only the snake's upper-left cell, do you know where the snake is?
2. Which cells must be empty for each move? Show `needs`.
3. In that picture, which two moves need the same two cells?
4. With no cleverness at all, how would you find the fewest moves? Show `every-route`, then step through it.
5. Which boxes are the same position? Does the second one tell us anything new?
6. Suppose the snake reaches a position in 2 moves, and later in 4. Could the later arrival ever help?
7. In what order should we explore, so that the first arrival is always the cheapest?
8. Show `two-grids`, then step through it. Why does a turn write its number in the other grid, at the same cell?
9. In the gap, the lower cell beside the snake is empty. Why can't it turn there?
10. How many positions are there on an n by n grid?

## Traps

- **Checking one cell for a turn.** Ask which cells the rule names. Let them run `counterclockwise-trap`, where this finds a route through a wall.
- **Marking cells instead of positions.** Ask where the snake's upper-left cell goes in a turn. Let them run `turn-needed`, where this finds no route.
- **Stopping as soon as the bottom-right cell is covered.** An upright snake can cover it too. Ask how the snake must lie at the end, and let them run `blocked-goal`, where this finds a route and there is none.

## Prerequisites

- A queue, a line where the first in is the first out.
- Breadth-first search on a grid with one marker moving a cell at a time.

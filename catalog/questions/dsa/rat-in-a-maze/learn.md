## Pattern

Backtracking on a grid: make a move, go on from there, then undo the move and try the next one.

## Key insight

A cell is in use only while the current route passes through it. Freeing each cell on the way back lets every other route use it.

## Questions that lead there

1. Show `question`. From the start, which moves can the rat take?
2. Which cells may a route never step into?
3. Why not write out every string of moves and check each one? How long can a route be in a 5 by 5 maze?
4. If you build a route one move at a time, what must you remember to know that a move is allowed?
5. The rat reaches the end cell. One route is saved. What has to happen before it can look for the next one?
6. Show `mark-and-free`, then step through it. What changes in the maze when a move is undone?
7. Show `whole-search`, then step through it. Why is row 0, column 1 a dead end the first time but not the second?
8. What would go wrong if no cell was ever freed? Show `never-freed`.
9. How do you know that no route is missed, and none is saved twice?

## Traps

- **Never freeing a cell.** Ask: "The first route is over. Who still needs its marks?" Let them run `open-three`.
- **Only moving down or right.** Ask: "Can a route ever need to go up to get past a wall?" Let them run `needs-up`.
- **Starting in a blocked cell.** Ask what the answer is when the first cell is 0. Let them run `start-blocked`.

## Prerequisites

- Recursion, and what a call still knows when the call it made returns.
- A grid as a list of rows, and the four neighbors of a cell.

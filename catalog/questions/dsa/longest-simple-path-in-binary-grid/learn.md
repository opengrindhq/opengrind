## Pattern

Depth-first search with backtracking on a grid: follow one route to its end, then undo its last move and try the next way.

## Key insight

A mark means "on this route now". Mark a cell on the way in and free it on the way out, so that every other route can use it. Record the moves each time the destination is reached, and keep the most.

## Questions that lead there

1. Show `question`. How many moves does the tinted route make? Can you find one that makes more?
2. A search for the fewest moves visits each cell once and stops at the destination. What would it return here?
3. Suppose you knew the longest route to a neighbour. Could you just add one move? What if that route already passes through this cell?
4. Rows and columns add up to at most 12. What does such a small grid let you do?
5. What must a route remember, so that it never uses a cell twice? Show `every-route`, then step through it.
6. Each move copies the whole list. How many routes are being followed at any one time? Then how many records of used cells do we need?
7. If all routes share one grid of marks, what must happen when a route steps back? Show `mark-and-free`, then step through it.
8. Stop at the second visit to row 0, column 2. Why may this route use it, when it was a dead end before?
9. What would happen if marks stayed on? Ask for a guess, then show `never-freed` and step through it.
10. How many ways on can a cell have once the route has come in? What does that say about the time?

## Traps

- **Finding the fewest moves.** Ask: "Is the first route to arrive always the longest?" Let them run `detour-trap`.
- **Never freeing a cell.** Ask: "The route has left this cell. Who else may need it?" Let them run `example-4`.
- **Walking on past the destination.** If it isn't marked either, a route can pass through it and come back. Let them run `two-by-two-full`, where that returns 4, not 2.
- **Not checking the source.** Ask: "When does your code look at the source's own value?" Let them run `blocked-source`.
- **Starting the best at 0.** Ask: "What do you return if no route arrives?" Let them run `example-3`.

## Prerequisites

- Recursion, and what each call keeps for itself.
- Moving up, down, left and right on a grid, and checking that a cell is inside it.

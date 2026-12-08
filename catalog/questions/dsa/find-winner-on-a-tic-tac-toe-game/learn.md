## Pattern

Play the moves on a small board in order, and stop at the first move that completes a line.

## Key insight

Before a move, no line can be complete, since the game would already have ended. So after a move, only a line through the square just played can have become complete. Checking those few lines after each move finds a win as soon as it happens. If no move wins, the answer depends only on whether the board is full.

## Questions that lead there

1. Which player's marks are on the board after the fifth move?
2. When does the game have to stop, and what can you conclude at that point?
3. After a move, which lines could have become complete, and why are the others not worth checking?
4. What decides between Draw and Pending when nobody has won?
5. Could a count of moves alone ever tell you the winner?

## Traps

- **Deciding by counting moves.** A count of moves can say who moved last, but it cannot say whether anyone has three in a line. Let them run `early-pending`.
- **Forgetting the diagonals.** A check of rows and columns alone misses a diagonal win. Let them run `main-diagonal-trap`.
- **Calling a full board a draw.** If the ninth move completes a line, that player wins. Let them run `last-move-win`.
- **Anti-diagonals.** The other diagonal runs from the top right to the bottom left, and is easy to forget. Let them run `anti-diagonal-win`.

## Prerequisites

- A two-dimensional grid, indexed by row and column.
- Checking every square of a line.

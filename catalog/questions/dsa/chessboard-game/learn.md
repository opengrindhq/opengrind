## Pattern

Win or lose for the player to move, worked out for every position, from the end of the game backwards. This is dynamic programming on a game.

## Key insight

A square wins when at least one jump lands on a losing square, and loses when none does. Every jump makes `x + y` smaller, so taking squares in that order means each answer is ready before it is needed.

## Questions that lead there

1. Show `question`. The counter is on (4, 4). Where can it go?
2. Put the counter on (1, 1). What happens to the player to move?
3. Now a square with one jump, and it lands on a square like that. Who wins, and why?
4. What if every jump lands on a square where the other player wins?
5. So how would you judge any square? Show `every-line`, then step through it.
6. Which square was judged twice? What would happen from (15, 15)?
7. Does the answer for a square depend on how the counter got there? Show `remember`, then step through it.
8. What does each jump do to `x + y`? Show `by-sum`, the first board only.
9. In what order could you fill the board, so that every answer you read is already there? Now show the second board.
10. How much work is left for each query once the board is full?

## Traps

- **Letting the stuck player win.** Ask: "The counter is on (1, 1) and it is your turn. What can you do?" Let them run `one-corner`.
- **Asking every jump to be good.** One good jump is enough, because the player to move chooses. Let them run `rising-row`.
- **Filling one column at a time.** One jump goes a column to the right, to a square not filled yet. Let them run `column-probe`.
- **Stopping one short of the edge.** The board runs to 15, not 14, in both directions. Let them run `far-corner`.

## Prerequisites

- Grids and loops over two indices.
- A function that calls itself, and storing an answer to use again.

A puzzle is a grid of two rows and three columns. Five cells hold the tiles 1 to 5. The sixth cell is empty, written as `0`.

In one step, you slide a tile into the empty cell. The tile must be directly above, below, left or right of it. The two swap places, and nothing else moves.

<figure data-figure="question"></figure>

Given the starting `board`, return the fewest steps that reach `[[1,2,3],[4,5,0]]`. If no steps can reach it, return `-1`. A board that starts there needs 0 steps.

## Constraints

- `board.length == 2`
- `board[i].length == 3`
- `board` holds each of the integers 0 to 5 exactly once

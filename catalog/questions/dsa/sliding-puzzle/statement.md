A puzzle sits on a grid with two rows and three columns. Five tiles carry the numbers 1 to 5, and the one empty cell holds 0.

In one step you may swap the empty cell with a tile directly above, below, left or right of it. Nothing else can move.

The target layout is `[[1,2,3],[4,5,0]]`, with the empty cell in the bottom right corner.

Starting from `board`, return the fewest steps needed to reach the target layout, or `-1` if no sequence of steps can reach it.

## Constraints

- `board.length == 2`
- `board[i].length == 3`
- `0 <= board[i][j] <= 5`
- Every value in `board` is different

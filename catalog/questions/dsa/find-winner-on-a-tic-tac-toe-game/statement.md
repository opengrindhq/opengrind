Two players, A and B, play tic-tac-toe on an empty board of three rows and three columns. They take turns, and A goes first. A always places an `X`, and B always places an `O`. Each move fills one empty square.

A player wins as soon as three of their marks fill a row, a column or a diagonal. The game ends at a win, or when all nine squares are filled. If the board fills and nobody has won, the game is a draw.

You are given `moves` in the order they were played. `moves[i] = [row, col]` is the square of the i-th move, with rows and columns counted from 0.

<figure data-figure="question"></figure>

Return:

- `"A"` if A has won,
- `"B"` if B has won,
- `"Draw"` if the board is full and nobody has won,
- `"Pending"` if the game is not over yet.

## Constraints

- `1 <= moves.length <= 9`
- `moves[i].length == 2`
- `0 <= row, col <= 2`
- No square appears twice in `moves`, and no move comes after the game has ended.

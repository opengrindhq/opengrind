Two players, A and B, play tic-tac-toe on a board of three rows and three columns. Player A always places X marks and plays first. Player B always places O marks.

Each move fills one empty square. The game ends as soon as one player has three of their marks in a row, a column or a diagonal. The game is a draw when all nine squares are filled and nobody has won. If the ninth move completes a line, that player wins rather than the game being a draw. No moves are played after the game has ended.

You are given `moves`, where `moves[i] = [row, col]` is the square of the i-th move, counting from zero for rows and columns. The moves are valid and no square is used twice.

Return:

- `"A"` if player A has won,
- `"B"` if player B has won,
- `"Draw"` if the game ended in a draw,
- `"Pending"` if the game is still going.

## Constraints

- `1 <= moves.length <= 9`
- `moves[i].length == 2`
- `0 <= row, col <= 2`
- No square appears twice in `moves`, and the moves follow the rules above.

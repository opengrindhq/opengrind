A tic-tac-toe board is a 3 by 3 grid. Each square holds `X`, `O`, or a space `' '` when it is empty. The board is given as three strings of three characters each.

Two players take turns placing marks in empty squares. The first player always places `X`, and the second always places `O`. A game ends as soon as one player has three of their marks in a row, a column or a diagonal, or when every square is filled. No mark is placed after the game has ended.

Return `true` if this board could appear partway through, or at the end of, a legal game. Otherwise return `false`.

## Constraints

- `board.length == 3`, and `board[i].length == 3` for each row
- Each `board[i][j]` is `'X'`, `'O'`, or `' '`

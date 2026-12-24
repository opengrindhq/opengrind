A tic-tac-toe board is a grid of 3 rows and 3 columns. It is given as three strings of three characters, one string for each row. Each character is `X`, `O`, or a space `' '` for an empty square.

<figure data-figure="question"></figure>

Two players take turns, and each turn places one mark in an empty square. The first player always places `X`, and the second always places `O`. The game ends as soon as a player has three of their marks in one row, one column or one diagonal. It also ends when every square is filled. No mark is placed after the end.

Return `true` if a legal game could show this board at some point: before the first move, partway through, or at the end. Otherwise return `false`. A board with a single `O` and nothing else gives `false`, because X moves first.

## Constraints

- `board.length == 3`, and `board[i].length == 3` for each row
- Each `board[i][j]` is `'X'`, `'O'`, or `' '`

## Scan the whole board after each move

After every move, check each row, each column and both diagonals for a line that belongs to one player. This is correct, because a win is always a full line. But each move costs about n squared work for a board of n by n, and a game can have up to n squared moves, so the total gets large on a 100 by 100 board.

## Count each player's marks per line

A move can only complete the lines it lies on: its row, its column, and a diagonal if it sits on one. So keep, for each player, a count for every row, every column, the main diagonal and the anti-diagonal. A move adds one to the counts it touches. If any of those counts reaches n, that player has won. Lines the move does not touch cannot change, so nothing else needs checking.

Take the first example on a 3 by 3 board. Player 1 takes the top row, one cell at a time. After the third move, the row count for row 0 is 2 and the column counts are 1 each. On the fifth move, player 1 takes the cell at (0, 2). The row count for row 0 reaches 3, which equals n, so the move returns 1.

The first approach costs O(n squared) per move. The second costs O(1) per move and O(n) space.

## Check the lines through each move

Place the moves on a three by three board, one at a time. Player A's marks are X and player B's are O, and they alternate, starting with A.

After each move, look at the three lines that could have just been completed: the row and column through the square, and a diagonal if the square lies on one. If one of them is full of the mover's mark, the game is won. The game stops there, so later moves are never read.

If the moves run out without a win, the game is a draw when all nine squares are filled and pending otherwise.

Take `[[0, 1], [0, 0], [1, 1], [2, 2], [2, 1]]`. After the first move, X sits at the top middle. O takes the top left, X the centre, O the bottom right, and X the bottom middle. The column through the middle has X at every row, so A wins on the fifth move.

The board is always three by three, so each move does a fixed amount of work. The whole game is O(1) time and O(1) space.

## Count for each line

Keep one count for each of the eight lines. Add one for an X move and subtract one for an O move. A count of three means A has filled that line, and minus three means B has. This avoids the board, and it is just as fast. It is a valid alternative with the same cost.

## Column plus row

Number the columns `a` to `h` as 1 to 8. Add the row number to the column number. If the sum is odd, the square is white. If it is even, the square is black.

The rule works because moving one square up or one square across changes the sum by exactly one. So every move flips the colour. Starting from `a1`, whose sum is 2 and which is dark, the colours alternate all the way across the board.

Take `e4`. The column `e` is 5 and the row is 4, so the sum is 9. That is odd, so the square is white. Now take `f8`. The column `f` is 6 and the row is 8, so the sum is 14. That is even, so the square is black.

The work is a fixed handful of steps on a two-character string, so the time is O(1) and the space is O(1).

Be careful with the characters. The column is a letter, so it has to be turned into a number before it is added. The row is a digit character, and it should be read as the number it stands for, not as a letter.

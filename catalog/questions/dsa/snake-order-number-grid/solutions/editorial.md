## Fill each row, reversing every other one

Row r, counting from 0, holds the numbers from r times n plus 1 to r times n plus n. Each row is a run of consecutive numbers, so we only need its first number. Write the row left to right. Rows with an odd index are then reversed, because the second row of the grid runs right to left, the third runs left to right again, and so on.

The first row, index 0, is never reversed. Joining the values with one space gives the string for that row.

Walk through n = 4. Row 0 starts at 1 and reads 1 2 3 4. Row 1 starts at 5, so it holds 5 6 7 8, which is reversed to 8 7 6 5. Row 2 starts at 9 and reads 9 10 11 12. Row 3 starts at 13, so it holds 13 to 16, reversed to 16 15 14 13.

The work is writing every number once: O(n^2) time for n rows of n values. The output itself takes O(n^2) space, and nothing else grows with n. Since every answer string has to be produced, no approach can do better than this on the output size.

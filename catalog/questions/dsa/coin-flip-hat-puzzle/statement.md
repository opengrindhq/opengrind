Eight rows of eight coins make a board. Cell `board[r][c]` has the number `r * 8 + c`, so the numbers run from 0 to 63 in row-major order. Each coin is `1` for heads or `0` for tails.

The decoded value of a board is the bitwise XOR of the numbers of all cells showing heads.

You are given a board and a secret number `secret`. You may flip at most one cell, which turns heads into tails or tails into heads. Return the number of the cell to flip so that the decoded value of the resulting board equals `secret`. If the board already has decoded value `secret`, return -1 and flip nothing.

## Constraints

- `board` is 8 by 8, and every value is `0` or `1`
- `0 <= secret <= 63`

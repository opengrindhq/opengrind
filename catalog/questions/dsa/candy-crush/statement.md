You are given a board with `m` rows and `n` columns. Each cell holds a candy, written as its type: an integer from 1 to 2000. The board starts full. Later, an empty cell is written `0`.

A **line** is three or more candies of the same type next to each other in one row or one column. Play the board in rounds:

1. **Mark** every candy that is in a line. One candy can be in both a row line and a column line.
2. **Clear** all the marked candies at the same moment. Their cells become empty.
3. **Fall.** In each column, the candies above an empty cell drop until they rest on another candy or on the bottom row. They keep their order. No new candies come in, so the empty cells end up at the top.

A fall can make new lines, and the next round clears those. Stop when a round has nothing to mark, and return the board as it is then.

The picture below shows the first example before and after.

<figure data-figure="question"></figure>

## Constraints

- `3 <= m, n <= 50`
- `1 <= board[i][j] <= 2000`

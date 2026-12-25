A pizza is a grid of `rows` by `cols` cells. The cell `pizza[r][c]` is `'A'` when it holds an apple, and `'.'` when it is empty.

Make `k - 1` cuts, one at a time, to get `k` pieces. Each cut is a straight line between two rows or two columns, across the whole piece that is left:

- A horizontal cut takes off the rows above it.
- A vertical cut takes off the columns to the left of it.

The part taken off is one finished piece. The next cut is made in what is left. After the last cut, what is left is the last piece.

<figure data-figure="question"></figure>

Count the ways to cut so that every piece, the last one too, holds at least one apple. Two ways are different if their cuts differ in direction, position or order. If there is no such way, the count is 0.

Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= rows, cols <= 50`
- `pizza.length == rows`, and every row has length `cols`
- `1 <= k <= 10`
- `pizza` contains only the characters `'A'` and `'.'`

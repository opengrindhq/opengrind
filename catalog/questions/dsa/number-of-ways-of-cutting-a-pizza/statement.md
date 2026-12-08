A pizza is a rectangle of `rows` by `cols` cells. The cell `pizza[r][c]` holds `'A'` when it has an apple, and `'.'` when it is empty.

You cut the pizza `k - 1` times, one cut at a time, to make `k` pieces. Each cut runs straight across the piece being cut, along a cell boundary, and is either horizontal or vertical. A horizontal cut takes off the top rows of that piece. A vertical cut takes off the left columns. The part taken off goes to one person, and the piece that is left gets cut again. The last piece left over goes to the last person.

Count the ways to make the cuts so that each of the `k` pieces holds at least one apple. Two ways are different if their lists of cuts differ in direction, in position, or in order.

Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= rows, cols <= 50`
- `pizza.length == rows`, and every row has length `cols`
- `1 <= k <= 10`
- `pizza` contains only the characters `'A'` and `'.'`

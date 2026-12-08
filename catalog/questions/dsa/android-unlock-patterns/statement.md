Nine dots sit in a 3 by 3 grid. Number them 1 to 9, left to right along each row, starting at the top row.

A pattern is a sequence of distinct dots. You visit them in the order given, and each step draws a straight line from one dot to the next. A pattern is valid when every dot that a line passes exactly through, between its two ends, is already in the sequence before that step. A line between two neighbouring dots never passes through another dot, so it is always fine.

Count the valid patterns that use at least `m` dots and at most `n` dots. Return that count.

## Constraints

- `1 <= m <= 9`
- `1 <= n <= 9`

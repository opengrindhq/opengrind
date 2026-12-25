Nine dots sit in a 3 by 3 grid. They are numbered 1 to 9, left to right along each row, starting at the top row.

A pattern is a sequence of one or more different dots. You visit them in the order given, and each step draws a straight line from one dot to the next.

A line may pass exactly over another dot on its way. That is allowed only if the dot passed over is already in the pattern. The line from 1 to 3 passes over 2, so 2 must come before that step. The line from 1 to 6 slips between the dots, so it is always allowed.

<figure data-figure="question"></figure>

Count the valid patterns that use at least `m` dots and at most `n` dots, and return that count. The same dots in a different order make a different pattern. If `m` is greater than `n`, no pattern fits, so return 0.

## Constraints

- `1 <= m <= 9`
- `1 <= n <= 9`

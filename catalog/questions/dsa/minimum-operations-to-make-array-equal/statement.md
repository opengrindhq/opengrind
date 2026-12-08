A row of `n` boxes holds odd numbers. Box `i`, counting from 0, starts with `2 * i + 1`, so the row begins 1, 3, 5, and so on.

In one move, pick two boxes, `x` and `y`. Take one unit out of box `x` and put it into box `y`. The total across all boxes never changes.

The aim is to make every box hold the same number. The task is always possible.

Return the fewest moves that leave all `n` boxes equal.

## Constraints

- `1 <= n <= 10^4`

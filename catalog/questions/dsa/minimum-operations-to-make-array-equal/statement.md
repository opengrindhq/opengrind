There are `n` boxes in a row. Box `i`, counting from 0, starts with `2 * i + 1` units, so the row begins 1, 3, 5, and so on.

In one move, you pick any two boxes, take one unit out of one and put it into the other.

<figure data-figure="question"></figure>

Return the fewest moves that leave the same number of units in all `n` boxes. This is always possible, and it takes 0 moves when `n` is 1.

## Constraints

- `1 <= n <= 10^4`

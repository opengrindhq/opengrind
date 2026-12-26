A board has 2 rows and `n` columns. Cover every square with dominoes. Each domino covers two squares that touch: side by side in one row, or one above the other in one column. Dominoes never overlap, and none sticks out of the board.

<figure data-figure="question"></figure>

Two coverings are different if some domino lies in a different place in one of them. A covering and its mirror image both count when they differ.

Return how many different coverings the board has. The count can be very large, so return its remainder when divided by `10^9 + 7`.

## Constraints

- `1 <= n <= 10^15`

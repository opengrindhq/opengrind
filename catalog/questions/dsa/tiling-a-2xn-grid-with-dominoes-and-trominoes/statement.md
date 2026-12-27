A strip has 2 rows and `n` columns. Cover every cell with these pieces, using as many of each as you like:

- A **domino** covers both cells of one column. It always stands upright and never lies flat across two columns.
- A **square** covers a 2 by 2 block of four cells.
- An **L-tromino** covers a 2 by 2 block with one corner cell left out. Any of the four corners can be the one left out.

<figure data-figure="question"></figure>

Pieces can't overlap or stick out of the strip.

Count the ways to cover the strip. Two ways are different if some piece sits in one of them but not in the other. The count can be very large, so return the remainder when it is divided by `10^9 + 7`.

## Constraints

- `1 <= n <= 10^6`

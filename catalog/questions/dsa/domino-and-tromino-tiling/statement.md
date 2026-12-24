A board has 2 rows and `n` columns. You have as many of these two tiles as you need:

- A **domino** covers two squares that share a side.
- A **tromino** covers three squares of a 2 x 2 block, in the shape of an L.

You can rotate both tiles.

<figure data-figure="question"></figure>

Count the ways to cover the whole board. Every square must be under exactly one tile, and no tile may stick out of the board. Two ways are different when some tile sits in one of them but not in the other. A cover and its mirror image both count when they differ.

The count can be very large. Return the remainder when it is divided by 10^9 + 7.

## Constraints

- `1 <= n <= 1000`

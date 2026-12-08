A strip is 2 cells high and `n` cells wide, so it has 2 x `n` cells. Cover every cell with pieces that don't overlap and don't stick out past the strip. The pieces are:
- A domino: both cells of one column. It only stands upright, so it never lies flat across two columns.
- A square: a 2 by 2 block of four cells.
- An L-tromino: a 2 by 2 block with one corner cell left out. All four rotations are allowed, one for each corner left out.

Count the ways to cover the strip. Two tilings are different if one places a piece that the other doesn't. Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= n <= 10^6`

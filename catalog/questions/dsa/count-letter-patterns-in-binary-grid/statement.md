Count the letters H, I and T in a grid of 0s and 1s. The grid is given as a list of rows.

Each letter is a 3 by 3 block of cells. Read top to bottom, the shapes are: H is `101`, `111`, `101`. I is `111`, `010`, `111`. T is `111`, `010`, `010`.

A block counts only if it stands alone. Look at the 12 cells that share an edge with the block from the outside, the cells just beyond its four sides. A block counts only if every one of those cells that lies inside the grid is 0. So two counted letters never overlap or share an edge. Two letters may still meet at a single corner, and then both count.

Return a list of three counts: the number of H blocks, the number of I blocks and the number of T blocks that count, in that order.

## Constraints

- `1 <= m, n <= 300`, where `m` is the number of rows and `n` is the number of columns
- Every cell is 0 or 1

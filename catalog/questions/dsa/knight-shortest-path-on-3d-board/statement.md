A knight moves on a three-dimensional board made of `size` by `size` by `size` cells. Each cell is named by three coordinates, `[x, y, z]`, each from 0 to `size - 1`.

A move picks two different axes. The knight moves two cells along one of them and one cell along the other, and each can go either way. The third coordinate stays the same. A move must land on the board.

<figure data-figure="question"></figure>

Given `size`, a `start` cell and a `target` cell, return the fewest moves that take the knight from the start to the target. If they are the same cell, return 0. If the target can't be reached, return -1.

## Constraints

- `1 <= size <= 30`
- `start` and `target` each have three coordinates, and each coordinate is from 0 to `size - 1`

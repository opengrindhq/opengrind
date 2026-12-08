A knight moves on a three-dimensional board made of `size` by `size` by `size` cells. Each cell is named by three coordinates, each from 0 to `size - 1`.

A knight move picks two different axes. It moves two cells along one of them and one cell along the other, and each of those two steps can go either way. The third axis stays put. The knight must stay on the board for every move.

Given the board size, a start cell and a target cell, return the fewest moves that take the knight from the start to the target. Return -1 if the target can't be reached.

## Constraints

- `1 <= size <= 30`
- `start` and `target` each have three coordinates, and each coordinate is from 0 to `size - 1`

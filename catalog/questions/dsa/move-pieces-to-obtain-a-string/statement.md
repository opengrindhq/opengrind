You are given two strings, `start` and `target`, of the same length. Each string holds only the letters `L` and `R` and the underscore `_`.

A letter is a piece and an underscore is an empty cell. In one move, an `L` steps one cell to its left, and an `R` steps one cell to its right. A piece can only step into an empty cell, so no two pieces share a cell, and a piece never jumps over another piece.

Return `true` if `start` can be changed into `target` by any number of moves, and `false` otherwise.

## Constraints

- `1 <= start.length == target.length <= 10^5`
- `start` and `target` contain only `L`, `R` and `_`.

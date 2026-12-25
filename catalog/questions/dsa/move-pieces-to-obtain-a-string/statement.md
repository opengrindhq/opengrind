You are given two strings, `start` and `target`, of the same length. Each is a row of cells. The letters `L` and `R` are pieces, and an underscore `_` is an empty cell.

In one move, one piece of `start` steps into the empty cell next to it:

- An `L` can only step to the left.
- An `R` can only step to the right.

<figure data-figure="question"></figure>

Two pieces never share a cell, and a piece never jumps over another.

Return `true` if some number of moves turns `start` into `target`, and `false` otherwise. If the two strings are already the same, no move is needed, so the answer is `true`.

## Constraints

- `1 <= start.length <= 10^5`
- `start.length == target.length`
- `start` and `target` contain only `L`, `R` and `_`.

You start at cell (0, 0) of an endless grid. Each letter is one move: E adds 1 to x, W subtracts 1 from x, N adds 1 to y, and S subtracts 1 from y.

You are given a string `moves` made only of the letters E, N, S and W. Following its moves in order from (0, 0) leads to some cell.

<figure data-figure="question"></figure>

Return the shortest string of moves that leads from (0, 0) to that same cell. If several shortest strings do, return the one that comes first in letter order: E, then N, then S, then W. If the moves end back at (0, 0), return an empty string.

## Constraints

- `0 <= len(moves) <= 100000`
- Each character of `moves` is E, N, S or W.

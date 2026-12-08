You start at cell (0, 0) on an infinite grid. Each letter is one move: E adds 1 to x, W subtracts 1 from x, N adds 1 to y, and S subtracts 1 from y.

You are given a string `moves` made only of the letters N, E, S and W. Following its moves from (0, 0) reaches some cell.

Return the shortest string of moves that reaches that same cell. If several shortest strings reach it, return the one that comes first in letter order, where E comes before N, N before S, and S before W.

## Constraints

- `0 <= len(moves) <= 100000`
- Each character of `moves` is N, E, S or W.

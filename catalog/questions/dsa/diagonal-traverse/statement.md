You are given a grid of integers `mat` with `m` rows and `n` columns. Either can be 1, and values can repeat.

Return all its values as one list, reading the grid one diagonal at a time.

Each diagonal here runs down and to the left: its next cell is one row lower and one column to the left. Number the diagonals from 0, starting at the top-left corner and ending at the bottom-right one. Diagonal 0 is the top-left cell alone.

- Read an even-numbered diagonal **up**, from its bottom-left end to its top-right end.
- Read an odd-numbered diagonal **down**, from its top-right end to its bottom-left end.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 10^4`
- `1 <= m * n <= 10^4`
- `-10^5 <= mat[i][j] <= 10^5`

You get a grid with `m` rows and `n` columns. Every cell starts at 0.

You also get a list `indices`. Each entry is a pair `[r, c]`, which means: add 1 to every cell in row `r`, and then add 1 to every cell in column `c`. The picks are applied in the order given, and the same pick can appear more than once.

Return how many cells hold an odd number after all the picks.

## Constraints

- `1 <= m, n <= 50`
- `1 <= indices.length <= 100`
- `0 <= indices[i][0] < m`
- `0 <= indices[i][1] < n`

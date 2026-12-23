You are given a grid, `mat`, with `m` rows and `n` columns. Every entry is `0` or `1`. Find the row with the most ones. If several rows tie for the most, take the one with the smallest row number. Row numbers start at 0.

<figure data-figure="question"></figure>

Return `[row, count]`: that row's number, and how many ones it has. A grid with no ones returns `[0, 0]`, because every row ties at zero.

## Constraints

- `1 <= m, n <= 100`
- Every row has `n` entries.
- Each entry is `0` or `1`.

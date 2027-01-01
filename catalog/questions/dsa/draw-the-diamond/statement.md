You are given a list of cases. Each case is three integers `r`, `c` and `s`. For each case, draw a grid of `r` rows and `c` columns of cells, where each cell holds a diamond of size `s`.

<figure data-figure="question"></figure>

Each cell is `2 * s` characters wide and `2 * s` characters tall. Number its rows and columns from 0. Take a character at row `i` and column `j` of its cell:

- `dy` is the number of rows from that character to the nearer of the two middle rows, `s - 1` and `s`. It is `s - 1 - i` when `i < s`, and `i - s` otherwise.
- `dx` is the same for columns, using `j`.
- `d` is `dy + dx`.

`d` decides the character:

- When `d` is less than `s - 1`, it is `o`.
- When `d` is more than `s - 1`, it is `e`.
- When `d` is exactly `s - 1`, it is a border. A border is `/` in the upper left and lower right quarters of the cell, and `\` in the upper right and lower left quarters.

Return every line of the picture for every case as one list of strings, in order. A case gives `r * 2 * s` lines, each `c * 2 * s` characters long. Nothing separates two cells or two cases.

## Constraints

- Input `cases` has one row `[r, c, s]` per case.
- `1 <= len(cases) <= 10`
- `1 <= r <= 100`, `1 <= c <= 100` and `1 <= s <= 10` for every case

You are given a list of cases. Each case is three integers `r`, `c` and `s`. For each case, draw a picture: a grid of `r` rows and `c` columns of cells, where each cell holds a diamond of size `s`.

Each cell is `2 * s` characters wide and `2 * s` characters tall. Number its rows and columns from 0. Take a character at row `i` and column `j` of its cell:

- `dy` is the number of rows from that character to the nearer of the two middle rows, `s - 1` and `s`. It is `s - 1 - i` when `i < s`, and `i - s` otherwise.
- `dx` is the same for columns.
- `d` is `dy + dx`.

When `d` is less than `s - 1`, the character is `o`. When `d` is exactly `s - 1`, it is a border. When `d` is more than `s - 1`, it is `e`. A border character is `/` in the upper left and lower right quarters of the cell, and `\` in the upper right and lower left quarters.

Return every line of the picture for every case, in order. A case gives `r * 2 * s` lines, each `c * 2 * s` characters long. Within a line, cells go from left to right; down the lines, cell rows go from top to bottom. All lines of the first case come before the lines of the second case, and so on.

## Constraints

- Input `cases` has one row `[r, c, s]` per case.
- `1 <= len(cases) <= 10`
- `1 <= r <= 100`, `1 <= c <= 100` and `1 <= s <= 10` for every case

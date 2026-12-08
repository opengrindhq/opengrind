## Count steps to the closest side

Pick a cell at row `i` and column `j` in a square of side `2N - 1`. Measure how many steps it is from each of the four sides: `i`, `j`, `2N - 2 - i` and `2N - 2 - j`. The smallest of these is how many layers the cell sits in from the outside. Its value is N minus that number.

Every cell gets its own constant-time formula, so you never have to think about the grid as a whole. The output has (2N - 1) squared cells, so the work is O(N^2) time, and the extra space beyond the output is O(1).

Here is a walkthrough with N = 2, a 3 by 3 grid:

| Cell | Steps to the closest side | Value (2 minus steps) |
|---|---|---|
| (0,0) | 0 | 2 |
| (0,1) | 0 | 2 |
| (1,0) | 0 | 2 |
| (1,1) | 1 | 1 |

The centre cell is the only one one step in. Every other cell lies on an edge, so it holds 2. Row 0 reads 2 2 2, row 1 reads 2 1 2, and row 2 reads 2 2 2. That's the answer for example 1.

No cell depends on any other cell, so the order you fill them in doesn't matter. Checking the corners and the centre by hand is a quick way to confirm the formula before you code it.

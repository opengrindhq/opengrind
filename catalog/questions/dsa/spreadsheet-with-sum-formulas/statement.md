Build a spreadsheet that keeps a number in each cell and works out sums of two terms.

The sheet has 26 columns, lettered `A` to `Z`, and its rows are numbered from 1. A cell's name is its column letter followed by its row number, such as `B7` or `C12`. Every cell starts at 0.

Implement the class `Spreadsheet`:

- `Spreadsheet(rows)` creates a sheet with `rows` rows.
- `set_cell(cell, value)` stores `value` in the named cell, replacing the number that was there.
- `reset_cell(cell)` puts the named cell back to 0. The cell may already be 0.
- `get_value(formula)` returns the total of a formula written `=X+Y`. Each of `X` and `Y` is a cell name or a plain number. Both may name the same cell. The formula is not stored in the sheet.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows <= 10^3`
- `0 <= value <= 10^5`
- A cell name is a capital letter from `A` to `Z`, followed by a row number from 1 to `rows`.
- A plain number in a formula is a whole number from 0 to `10^5`.
- At most `10^4` calls in total are made to `set_cell`, `reset_cell` and `get_value`.

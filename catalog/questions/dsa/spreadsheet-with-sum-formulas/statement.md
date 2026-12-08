Build a spreadsheet that stores integers in named cells and answers two-term sum formulas.

The sheet has 26 columns, lettered `A` to `Z`, and a number of rows chosen when it is created. Every cell starts at 0. A cell name is one column letter followed by a row number counted from 1, such as `B7`. Each cell holds a whole number from 0 up to 100000.

Implement the Spreadsheet class:

- `Spreadsheet(rows)` creates a sheet with the given number of rows, where every cell starts at 0.
- `set_cell(cell, value)` stores `value` in the named cell, replacing whatever was there.
- `reset_cell(cell)` puts the named cell back to 0.
- `get_value(formula)` takes a formula with two terms, written `=X+Y`. Each term is a cell name or a plain number, and the method returns the total. A cell that was never set, or was reset, contributes 0.

## Constraints

- `1 <= rows <= 10^3`
- `0 <= value <= 10^5`
- Each formula is `=X+Y`, where each term is a valid cell name or a plain number from 0 to `10^5`
- A cell name is a capital letter from `A` to `Z`, followed by a row number from 1 to `rows`
- At most `10^4` calls in total are made to `set_cell`, `reset_cell` and `get_value`

Design a spreadsheet that holds numbers and sum formulas. Its rows are numbered from 1 to `height`, and its columns are lettered from `A` to `width`. Every cell starts at 0.

Implement the class `Excel`:

- `Excel(height, width)` creates the sheet. `width` is the letter of the last column.
- `set(row, column, val)` puts the number `val` in the cell. If the cell had a formula, the formula is gone.
- `sum(row, column, numbers)` puts a formula in the cell, replacing whatever was there, and returns its value. Each string in `numbers` names one cell, such as `B3`, or a range, such as `B2:C4`. A range is every cell in the rectangle from its top-left cell to its bottom-right cell. The formula's value is the total of all the cells named. A cell named twice is added twice.
- `get(row, column)` returns the value of the cell. For a formula, that is the total of the cells it names as they are now, even if they changed after the `sum` call. Those cells may hold formulas too.

<figure data-figure="question"></figure>

## Constraints

- `1 <= height <= 26`, and `width` is a letter from `A` to `Z`.
- `1 <= row <= height`, and `column` is a letter from `A` to `width`.
- `0 <= val <= 100`.
- `numbers` has one to three strings. Together they name at most three cells, counting every cell inside a range and every repeat.
- Every cell a formula names is in a row above the formula's own cell, so no formula depends on itself.
- Every value, including every sum, is at most `10^15`.
- At most 1000 calls are made to `set`, `get` and `sum` in total.

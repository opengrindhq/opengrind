Design a spreadsheet that holds numbers and sum formulas. The sheet has rows numbered from 1 to `height`, and columns lettered from `A` to `width`. Every cell starts at 0.

Implement the class `Excel`:

- `Excel(height, width)` creates the sheet. `width` is a column letter.
- `set(row, column, val)` puts the number `val` in the cell and removes any formula the cell had.
- `sum(row, column, numbers)` puts a formula in the cell and returns its value. Each string in `numbers` names either one cell, such as `B3`, or a rectangle, such as `B2:C4`. A rectangle is named by its top-left cell and then its bottom-right cell, and it stands for every cell inside it. The value of the formula is the total of everything named, using the current value of each cell. A cell named twice is added twice.
- `get(row, column)` returns the value of the cell. A cell that holds a formula always shows the total of the cells it names right now, so a change to any of them shows up at once.

## Constraints

- `1 <= height <= 26`, and `width` is a letter from `A` to `Z`.
- `1 <= row <= height`, and `column` is a letter from `A` to `width`.
- `0 <= val <= 100`.
- `numbers` has one to three strings. Together they name at most three cells, counting every cell inside a rectangle.
- Every cell a formula names lies in a row above the cell holding the formula, so no formula depends on itself.
- Every value, including every sum, is at most `10^15`.
- At most 1000 calls are made to `set`, `get` and `sum` in total.

A spreadsheet cell is named by a column letter followed by a row number, such as `B7`. Columns run from `A` for the first column, to `B` for the second, and so on up to `Z`. Rows start at 1.

A range is written as two cells joined by a colon, such as `B3:C4`. The first cell is the top left corner of the range, and the second cell is its bottom right corner.

Return every cell inside the range, each written as a string like `B3`. Order the list by column, from left to right. Within each column, order the cells from top to bottom.

## Constraints

- `s` has exactly five characters, in the form `<letter><digit>:<letter><digit>`
- The letters are `A` to `Z`, and the first letter is no later than the second.
- The digits are `1` to `9`, and the first digit is no larger than the second.

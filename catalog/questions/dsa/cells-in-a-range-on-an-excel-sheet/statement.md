A spreadsheet cell is named by its column letter and then its row number, such as `B7`. Columns run from `A` to `Z`, left to right. Rows are numbered from 1, top to bottom.

A range is two cells joined by a colon, such as `B3:C4`. The first is the top left corner of a block of cells, and the second is its bottom right corner. The two corners can be the same cell.

<figure data-figure="question"></figure>

Given a range `s`, return the names of all the cells in the block, corners included. Go column by column, from left to right. Within a column, go from top to bottom.

## Constraints

- `s` has exactly five characters, in the form `<letter><digit>:<letter><digit>`.
- The letters are `A` to `Z`, and the first is never later than the second.
- The digits are `1` to `9`, and the first is never larger than the second.

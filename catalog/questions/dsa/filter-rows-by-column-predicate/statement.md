You get a table as a list of rows. Every row has the same number of cells, and every cell is a string.

You also get a column number (counting from 0), an operator and a value. Keep the rows whose cell in that column passes the test, and return them in their original order, unchanged.

<figure data-figure="question"></figure>

The operators are:

- EQ: the cell is the same as the value.
- LT: the cell comes before the value in text order.
- GT: the cell comes after the value in text order.
- INCLUDES: the value appears inside the cell as a run of characters. An empty value appears in every cell, so every row passes.

Text order compares one character at a time by character code, so `9` comes after `10`. When one text is the start of a longer one, the shorter comes first. So an empty cell comes before any other text.

## Constraints

- `0 <= rows.length <= 10^5`
- Every row has between 1 and 10 cells, and all rows have the same count.
- Each cell is 0 to 10 characters, lowercase letters and digits only.
- `0 <= column` and `column` is less than the number of cells in each row.
- `op` is one of `EQ`, `LT`, `GT`, `INCLUDES`.
- `value` is 0 to 10 characters, lowercase letters and digits only.

## List the rows, then sort

Finding the cells is easy: they fill a block. The catch is the order. We read a page along its rows, but the answer goes down its columns.

First, split the range. In `E7:F9`, character 0 is the first column and character 1 is the first row. Character 2 is the colon. Characters 3 and 4 are the last column and last row.

Letters have character codes that go up by one, so `F` is one more than `E`. That lets us count through columns as we count through rows, then turn each code back into a letter.

Now read the block like a page: take each row, and go across its columns. That finds every cell, but lists them in row order. Sorting the names fixes it.

The picture below walks the range `E7:F9`. Watch the two tints alternate in the list, then separate when it is sorted.

<figure data-figure="by-rows"></figure>

Sorting as text compares the letter first, then the digit. That is the order we want, but only because every row is a single digit. With rows past 9, `A10` would sort before `A9`.

### Cost

Say the range has `c` columns and `r` rows. Listing the cells takes one step each, `c × r` in all. Sorting them takes O(c × r × log(c × r)) time, which is more than the listing. The two lists take O(c × r) space.

The sort is there only to repair the order we wrote the cells in. So we can write them in the right order instead.

## Walk the columns, then the rows inside each one

The answer finishes a whole column before it starts the next. So hold the column still while the row moves.

In code, that means the column loop goes on the outside and the row loop inside it. This shape is called nested loops. The inner loop runs from the first row to the last for each column. Every time the outer loop moves on, the inner one starts again at the first row.

The picture below runs this on the same range. Watch what happens after `E9`: the column changes, and the row goes back to 7.

<figure data-figure="by-columns"></figure>

### Why the order is right

Two cells in the same column are written in row order, because the inner loop counts up. Two cells in different columns are written in column order, because one column ends before the next begins. Those are the two rules the question gives. Each pair of a column and a row comes up once, so no cell is missing or repeated.

Swapping the two loops, with no sort after, is the easy mistake. On `M2:N5` it gives `M2, N2, M3, ...`, but `M3` should come second. A range with only one row or one column hides this, because both orders are then the same.

Both loops must include their last value. On `A1:A1` a loop that stops one short returns an empty list instead of `A1`.

### Cost

Each cell is built once and added to the end of the list. That is O(c × r) time. The answer itself holds `c × r` names, so no method can take fewer steps. The list takes O(c × r) space, and everything else is a few numbers. The largest range, `A1:Z9`, has 26 × 9 = 234 cells.

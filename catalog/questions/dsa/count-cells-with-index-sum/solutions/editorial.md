## Check every row

The grid can have 10¹⁵ rows, so visiting every cell is out of the question. But we don't need every cell.

Pick a row `i`. The sum must be `q`, so the column must be `q - i`. No other column in that row works. So a row gives one cell, or none when that column is outside the grid.

That gives a first solution: visit each row, work out its column, and count it if the column is between 1 and `n`. The picture below runs this on the second example, with `n = 4` and `q = 7`. Watch rows 1 and 2, whose columns don't exist.

<figure data-figure="every-row"></figure>

This is correct, because every row is checked and no row can hold two matching cells. It takes O(n) time and O(1) space. For 10¹⁵ rows, even a billion checks a second would take over 11 days.

## Count from the bounds

Going one row down moves the matching cell one column left. So the rows that fail can only be at the top or the bottom. The rows that count are one unbroken run, and we only need its first and last row.

The column `q - i` must fit on both sides:

- It can't be past `n`, so `i` is at least `q - n`.
- It can't be below 1, so `i` is at most `q - 1`.

The row itself must also be between 1 and `n`. Together, the first row is `low = max(1, q - n)` and the last is `high = min(n, q - 1)`.

The picture below finds both on the second example. Here `q` is large, so the top rows are cut off.

<figure data-figure="far-rows"></figure>

When `q` is small, the other end is cut. The third example has `n = 6` and `q = 6`, and its last row would need column 0.

<figure data-figure="near-rows"></figure>

The number of rows from `low` to `high` is `high - low + 1`. The plus one is there because both ends count. An answer worked out directly like this, with no loop, is called a closed form.

### Why it is correct

A row counts exactly when it is in the grid and its column is in the grid. Those are the four limits above, and `low` and `high` are the tightest of them. Since `q` is from 2 to `2n`, `low` is never past `high`, so the count is at least 1.

The usual mistake is to keep only the upper limit and return `min(n, q - 1)`. That works while `q` is at most `n + 1`. On `n = 3` and `q = 5` it returns 3, but row 1 would need column 4. The answer is 2.

### Cost

Two comparisons and two subtractions give the bounds, whatever the size of the grid. That is O(1) time and O(1) space. The numbers reach 2 × 10¹⁵, so use a 64-bit integer.

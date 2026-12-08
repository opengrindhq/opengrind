## Turn each list into a number and multiply

Read each list into one whole number, multiply the two, and write the product out as nodes. In Python this is correct for any length, because integers have no size limit. Most languages do not allow that, and an interviewer will usually ask you to work digit by digit. Reading and writing the digits take one step per digit, and the multiply itself is the language's work.

## Add each pair of digits into its column, then carry

Count places from the right. The last digit of each list is place 0. A digit `x` in place `p` of the first list, multiplied by a digit `y` in place `q` of the second, makes `x * y` in place `p + q`. So every pair lands in one column, and the column for a pair is known from where its digits sit.

Add every pair's product into its column's total. Then walk the columns from the right: keep each total's last digit, and carry the rest into the next column. Stop when you run out of columns, and drop leading zeros at the front.

On the example `123` times `45`:

| Place from right | Pairs in this column | Total with carry in | Digit | Carry out |
|---|---|---|---|---|
| 0 | 3 * 5 = 15 | 15 | 5 | 1 |
| 1 | 2 * 5 = 10, 3 * 4 = 12 | 22 + 1 = 23 | 3 | 2 |
| 2 | 1 * 5 = 5, 2 * 4 = 8 | 13 + 2 = 15 | 5 | 1 |
| 3 | 1 * 4 = 4 | 4 + 1 = 5 | 5 | 0 |

Read the digits from the top: 5, 5, 3, 5, which is 5535.

With `N` digits in the first list and `M` in the second, there are `N * M` pairs and `N + M` columns: O(N * M) time and O(N + M) space. At 100 digits each, that is 10,000 products, so the limits don't separate this from the other approaches.

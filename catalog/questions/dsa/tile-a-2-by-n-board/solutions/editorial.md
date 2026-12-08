## Count column by column

Let `ways(k)` be the number of coverings of a board with `k` columns. Look at the last column. Either one vertical domino covers it, and the other `k - 1` columns are covered in `ways(k - 1)` ways. Or a pair of horizontal dominoes, one above the other, covers the last two columns, and the other `k - 2` columns are covered in `ways(k - 2)` ways. So `ways(k) = ways(k - 1) + ways(k - 2)`.

Keep the last two counts, step forward one column at a time, and reduce each sum modulo `10^9 + 7`.

Walk through `n = 5`. The pairs of counts go `(1, 1)`, `(1, 2)`, `(2, 3)`, `(3, 5)`, `(5, 8)`. After four steps the second number is 8, the answer for 5 columns.

This takes `O(n)` time and `O(1)` space. It is fine for small boards, but far too slow for `10^15` columns.

## Repeated squaring of a matrix

One step of the count is a fixed 2 by 2 matrix applied to the last two counts. Taking that matrix to the power `n` moves `n` steps at once, and the top-left entry of the result is the answer.

Walk through `n = 5`. Five is `101` in binary, so the work is the matrix to the power 1 times the matrix to the power 4. The fourth power is `[[5, 3], [3, 2]]`. Multiplying that by the matrix once gives a top-left entry of `5 + 3 = 8`.

Squaring the matrix doubles the number of steps it covers, so about 50 squarings reach `10^15` columns. Each multiplication reduces modulo `10^9 + 7`. This takes `O(log n)` multiplications of 2 by 2 matrices, and `O(1)` space.

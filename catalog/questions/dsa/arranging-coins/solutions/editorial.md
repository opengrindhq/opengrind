## Place coins one at a time

Walk through the coins in order. Each row has one more slot than the row before, so keep the size of the current row and how many coins sit in it. When a row is full, count it and start the next one a size larger.

This is correct, and it's O(n) time, O(1) space. It's fine for small `n`, but `n` can be about two billion, so it is too slow at the top of the range.

## Peel off whole rows

Take the rows off the pile instead of single coins. Row 1 needs 1 coin, row 2 needs 2, and so on. While the coins left cover the next row, take that row away and count it.

On `n = 14`: 14 leaves 13 after row 1, then 11 after row 2, 8 after row 3, and 4 after row 4. Row 5 needs 5 coins, and only 4 are left, so the answer is 4.

The number of rows is about the square root of `2n`, so this is O(√n) time, O(1) space. It is fast enough at the top of the range.

## Search the row count

If `k` complete rows fit, every smaller count of rows fits too. So the answer is the largest `k` where the first `k` rows fit: `k(k+1)/2 <= n`.

Test a middle value of `k`. If it fits, the answer is at least that big, so search higher. If it does not fit, search lower. The top of the search can be 100,000 for these limits, because the answer never passes 65,535. Keep the product in a wide integer.

This is O(log n) time, O(1) space, and it is the one to write in an interview.

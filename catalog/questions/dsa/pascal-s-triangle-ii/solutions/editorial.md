## Build every row up to the target

Start with the row `[1]`. Each new row starts and ends with 1, and every middle entry is the sum of the two entries directly above it in the previous row. Repeat until you reach the requested row, and return it.

This is correct and simple. It builds every row on the way, so the time is O(n^2) and the space to keep all the rows is O(n^2). At 33 rows that is instant, so the approach is fast enough at these limits.

## Update one row in place, from the right

Keep a single row and update it once per new row. The trick is the direction: work from the right end toward the left. When an entry is updated, it adds the entry to its left, which has not changed yet in this pass, so it still holds the value from the row above.

This needs only O(n) space, with O(n^2) time because each of the n rows updates up to n entries.

## Multiply up from the first entry

Look at how one entry leads to the next. In row `n`, the entry at position `k` is the entry at position `k - 1` times `(n - k + 1)`, divided by `k`. Start from the first entry, which is 1, and build the whole row in one pass. The division is always exact, so every value is a whole number.

Take row 4 as a walkthrough: 1, then 1 × 4 / 1 = 4, then 4 × 3 / 2 = 6, then 6 × 2 / 3 = 4, then 4 × 1 / 4 = 1. The row is 1, 4, 6, 4, 1.

Each entry costs one multiplication and one division, so the time is O(n) and the space is O(n). Only the middle product can be large, so it is taken in a wider integer when the language's integers are 32 bits.

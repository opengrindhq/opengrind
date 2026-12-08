## Count each number's ones

Go through every whole number from 0 to n, write it out, and count its 1s. Add up the counts. This is correct, and for small n it is quick. But the work grows with n, and at a billion it cannot finish in time.

## Count the ones in each column

Look at one column at a time, starting from the units. For a column with place value `p` (1, 10, 100, ...), split n into three parts: the digits above the column (`high`), the digit in it, and the digits below it (`low`). This column cycles through a round of `10p` numbers, and each complete round holds `p` numbers with a 1 in this column. There are `high` complete rounds, so the column always adds `high × p`. Then the digit decides what the last, unfinished round adds:

- If the digit is 0, nothing more. The round has not reached a 1 yet.
- If the digit is exactly 1, the round is partly done. The numbers up to n that have a 1 here are the ones from the start of the round to n, which is `low + 1` numbers.
- If the digit is above 1, the round has passed its 1s completely, so it adds `p` more.

Add the contributions of every column. Walk through `n = 21`:

| Column (place) | Digits above | Digit | Digits below | Added |
|---|---|---|---|---|
| units (1) | 2 | 1 | 0 | 2 × 1 + (0 + 1) = 3 |
| tens (10) | 0 | 2 | 1 | 0 + 10 = 10 |

The total is 13. The loop runs once per column, so the time is O(log n) and the space is O(1). The answer for n up to a billion fits in a 32-bit integer, but the intermediate products are checked with 64-bit integers to be safe.

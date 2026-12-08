## Add column by column with a carry

Line the two strings up on the right, as you would on paper. Start at the last digit of each. In every column add the two digits and the carry from the column to the right. Write the low bit of that total, and carry the high bit to the left. Keep going while either string has digits left or a carry is waiting.

Take `a = "1011"` (eleven) and `b = "110"` (six):

| Column (from right) | a | b | Carry in | Total | Write | Carry out |
|---|---|---|---|---|---|---|
| 0 | 1 | 0 | 0 | 1 | 1 | 0 |
| 1 | 1 | 1 | 0 | 2 | 0 | 1 |
| 2 | 0 | 1 | 1 | 2 | 0 | 1 |
| 3 | 1 | 0 | 1 | 2 | 0 | 1 |
| 4 | 0 | 0 | 1 | 1 | 1 | 0 |

Read the written digits from the bottom up: `10001`, which is seventeen.

Each column looks at only two digits and one carry, and each string is read once. With `n` as the longer length, that is O(n) time. The result string needs O(n) space.

The last row matters. Even though neither string has a digit left there, the carry still makes a new digit, so the loop must keep going while a carry is waiting.

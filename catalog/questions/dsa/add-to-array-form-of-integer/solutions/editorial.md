## Carry from the right, starting at k

Add the two numbers the way you would by hand, starting from the last digit. Each column adds its digit to the leftover from the column before. The leftover is what passes one place to the left. The digit written in each column is the last digit of that total.

The trick is to start the leftover at `k` itself. The first column then adds the last digit of `num` to all of `k`. Each later column adds its digit to whatever `k` has left over. Once the digits of `num` run out, any leftover is written as extra digits on the left.

Walk through `num = [4, 8, 1]` with `k = 99`, which is 481 plus 99:

| Column | Digit of num | Leftover in | Sum | Digit written | Leftover out |
|---|---|---|---|---|---|
| 1 (ones) | 1 | 99 | 100 | 0 | 10 |
| 2 (tens) | 8 | 10 | 18 | 8 | 1 |
| 3 (hundreds) | 4 | 1 | 5 | 5 | 0 |

The digits written, read from the bottom up, are 5, 8, 0. The answer is `[5, 8, 0]`.

The loop visits each digit of `num` once, and the leftover is worked out a digit at a time. So the time is O(n) for n digits, plus at most a few steps for the digits of `k`. The output takes O(n) space.

## Test every number

The limit is 1000, so a direct check is fast enough. Go through the numbers from 1 to `num`. For each one, add up its digits and see whether that total is even. Count the ones that pass.

Here is the first example, `num = 12`:

| Number | Digit sum | Even? |
|---|---|---|
| 1 | 1 | no |
| 2 | 2 | yes |
| 3 | 3 | no |
| 4 | 4 | yes |
| 5 | 5 | no |
| 6 | 6 | yes |
| 7 | 7 | no |
| 8 | 8 | yes |
| 9 | 9 | no |
| 10 | 1 | no |
| 11 | 2 | yes |
| 12 | 3 | no |

The even ones are 2, 4, 6, 8 and 11, so the answer is 5.

Note that 10 is even as a number but not in its digit sum. The check has to look at the digits, not at the number's parity.

Complexity: there are `num` numbers, and each has at most four digits, so the time is O(num · log num), where the log counts digits. The extra space is a counter and a running digit total, so O(1). At this size that is quick, and no cleverer method is needed.

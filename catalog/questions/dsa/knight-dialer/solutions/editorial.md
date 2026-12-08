## Count the numbers that end on each digit

A dialed number is only extended by one digit at a time, and the next digit depends only on the last one. So instead of listing numbers, keep how many of them end on each digit.

Start with one number for every digit: a dialed number of length 1 can be any digit. To get the counts for one length longer, a digit's new count is the sum of the old counts of the digits the knight can jump from. Those jump lists are short: the digit 5 has no jumps at all, and no jump lands on it, so its count is zero after the first step.

Repeat this `n - 1` times. The answer is the sum of the ten counts. Each count can be very large, so take each sum modulo 10^9 + 7 as you go; the remainder of the final sum is the answer.

Each jump updates ten counts with a few additions each, so the method takes O(n) time and O(1) space.

For `n = 4`, the counts for each last digit are:

| Length | 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | Total |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 1 | 1 | 1 | 1 | 1 | 1 | 1 | 1 | 1 | 1 | 10 |
| 2 | 2 | 2 | 2 | 2 | 3 | 0 | 3 | 2 | 2 | 2 | 20 |
| 3 | 6 | 5 | 4 | 5 | 6 | 0 | 6 | 5 | 4 | 5 | 46 |
| 4 | 12 | 10 | 10 | 10 | 16 | 0 | 16 | 10 | 10 | 10 | 104 |

The answer for `n = 4` is 104.

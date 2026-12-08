## Flip the sign as you go

Read the digits from left to right. Keep a running total and a sign, starting at plus. Add each digit times the sign, then flip the sign for the next digit. The sign only depends on how many digits came before, so one flip per digit is all the bookkeeping there is.

On the first example, `n = 1234`:

| Digit | Sign | Contribution | Running total |
|---|---|---|---|
| 1 | plus | +1 | 1 |
| 2 | minus | -2 | -1 |
| 3 | plus | +3 | 2 |
| 4 | minus | -4 | -2 |

The answer is -2.

Counting the signs from the last digit looks similar, but it puts the plus in the wrong place whenever the number has an even count of digits. Starting from the first digit avoids that.

Complexity: the loop runs once per digit. A number up to 10^9 has at most 10 digits, so the work is O(d) time, where d is the digit count. Splitting the number into digits takes O(d) space. Nothing else grows with the input.

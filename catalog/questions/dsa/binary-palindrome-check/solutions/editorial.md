## Rebuild the number reversed

Read the bits of `n` from the lowest one upward. Keep a new number, starting at 0. Each step, double the new number and add the lowest bit of `n`, then shift `n` down by one bit. The bits come off `n` from the bottom and go onto the new number from the bottom, so they end up in reverse order. When `n` reaches 0, the new number is the binary form of `n` read backwards.

`n` is a palindrome exactly when the new number equals `n`. The reversed form may lose its leading zeros as a number, but that is harmless: two numbers are equal only if their binary forms are equal, and equal binary forms have the same length.

Walk through `n = 10`, whose binary form is 1010:

| Step | Bit taken | `n` left | New number |
|---|---|---|---|
| start | | 10 | 0 |
| 1 | 0 | 5 | 0 |
| 2 | 1 | 2 | 1 |
| 3 | 0 | 1 | 2 |
| 4 | 1 | 0 | 5 |

The new number is 5, which is 101 in binary, not 10. So `n = 10` is not a palindrome.

Time is O(log n): one step per bit, and `n` is at most 10^15, so there are at most 50 steps. Space is O(1). Converting to a string and comparing it with its reverse also takes O(log n) time, but it needs extra memory for the string.

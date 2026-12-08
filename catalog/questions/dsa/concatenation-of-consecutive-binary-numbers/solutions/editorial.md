## Join the binary strings

Write every number from 1 to `n` in binary, join the pieces in order, read the whole string as one binary number, and take the remainder modulo `10^9 + 7`. Python integers have no size limit, so this gives the right answer. It is slow in a different way: the string has about `n × log₂ n` digits, so the time and the space are O(n log n).

## Shift the running value and add

Keep one running value, starting at 0. For each number `i`, write `i` after everything already there. That moves the running value left by the number of binary digits in `i`, then adds `i` into the empty places. Take the remainder after every step. The remainder of a shifted sum depends only on the remainder of what it came from, so the answer does not change, and the value stays small enough for a 64-bit integer. This is O(n) time and O(1) space.

On `n = 5`, the running value goes like this:

| `i` | Digits in `i` | Running value before | Shift, add, remainder |
|---|---|---|---|
| 1 | 1 | 0 | 0 shifted by 1, plus 1 = 1 |
| 2 | 2 | 1 | 1 shifted by 2, plus 2 = 6 |
| 3 | 2 | 6 | 6 shifted by 2, plus 3 = 27 |
| 4 | 3 | 27 | 27 shifted by 3, plus 4 = 220 |
| 5 | 3 | 220 | 220 shifted by 3, plus 5 = 1765 |

The answer is 1765, the same as reading `11011100101` as a binary number.

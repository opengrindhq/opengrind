## Test each digit against the whole number

Take the digits of `num` one at a time, from the last one back. For each digit `d`, check `num % d == 0` using the original `num`. Count the digit when the remainder is zero. A digit that repeats is counted at every position where it appears.

A number up to a billion has at most 10 digits, so the work is a few steps per number. The time is O(log n), since the digit count grows with the number's size, and the space is O(1).

The mistake to avoid is dividing `num` down as you go and testing each digit against what is left. On 36, that would test the digit 6 against 3 and miss it.

Walk through `num = 1256` from the example:

| Digit (from the right) | `1256 % digit` | Divides? |
|---|---|---|
| 6 | 2 | no |
| 5 | 1 | no |
| 2 | 0 | yes |
| 1 | 0 | yes |

Two digits divide 1256, so the answer is 2.

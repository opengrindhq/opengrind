## Use the 32-bit pattern, then peel off hex digits

Hex writes a number in base 16. Each digit is a remainder after dividing by 16, and the digits 10 to 15 are the letters `a` to `f`.

Work out the digits from the bottom. Take the remainder after dividing by 16. That is the last digit. Divide by 16 to drop it, and repeat until nothing is left. The digits come out in reverse, so turn them around at the end.

A negative number first becomes its 32-bit pattern. Add 2 to the power 32 to it, and then the same loop works. For `-16` that gives 4294967280. Its remainder after dividing by 16 is 0, then 15 over and over, so the digits are `0` and seven `f`s, which read as `fffffff0`.

Zero is the one case the loop skips, so it gets its own answer, `"0"`.

Walk through `num = 255`:

| Number | Remainder by 16 | Digit | Number after dividing by 16 |
|---|---|---|---|
| 255 | 15 | `f` | 15 |
| 15 | 15 | `f` | 0 |

The digits read `f`, `f`, so the answer is `ff`.

The loop runs once per hex digit. A 32-bit value has at most eight digits, so the time is O(1), and the space for the digits is O(1) too.

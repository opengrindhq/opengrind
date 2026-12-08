## Multiply one at a time

Turn the digits into one whole number `b`, then multiply a running result by `a` `b` times, taking the remainder after 1337 at each step. This is clearly correct, but `b` can have 2,000 digits, so the loop would never end. It is only useful for small exponents, and it makes a good first idea to check against.

## Build the exponent one digit at a time

Start with 1. The exponent read so far is `e`, and the running result is `a` to the power `e`, reduced mod 1337. When the next digit `d` arrives, the new exponent is `10 * e + d`. So:

`a^(10e + d) = (a^e)^10 * a^d`

That means each digit needs two small powers: the running result raised to the tenth power, and `a` raised to `d`. Reduce both mod 1337 before multiplying, so every number stays small. There is one step per digit, so the work is O(L) for L digits, and the space is O(1).

Walk through `a = 5`, `b = [2, 6]`, which is the exponent 26.

| Digit | Running result before | Tenth power of result | Power of 5 | Running result after |
|---|---|---|---|---|
| 2 | 1 | 1 | 5² = 25 | 25 |
| 6 | 25 | 25¹⁰ mod 1337 = 578 | 5⁶ mod 1337 = 918 | 578 × 918 mod 1337 = 1152 |

The answer is 1152.

The optimal approach runs in O(L) time, with two constant-cost powers per digit, and O(1) space.

## Multiply x by itself n times

For a negative `n`, replace `x` with `1 / x` and `n` with `-n`. Then start from 1 and multiply by `x` once for each step of `n`.

But the loop runs `n` times. With `n` near two billion, that is far too many multiplications. O(|n|) time, O(1) space.

## Square the base and halve the exponent

Write `n` in binary. Each bit tells you whether to multiply the result by the current power of `x`. The powers are `x`, `x²`, `x⁴`, `x⁸` and so on, so each square doubles how far the power has come, and each halving of `n` removes one bit.

For a negative `n`, first take `1 / x` and flip the sign of `n`. Then the same loop applies.

Take `x = 3` and `n = 4`. In binary, 4 is `100`.

| Round | `n` | Bit | Result | Base after the round |
|---|---|---|---|---|
| Start | 4 | | 1 | 3 |
| 1 | 4 | 0, no multiply | 1 | 9 |
| 2 | 2 | 0, no multiply | 1 | 81 |
| 3 | 1 | 1, multiply | 81 | 6561 |

The loop ends when `n` is 0, with the answer 81.

At most 32 rounds cover any exponent that fits in 32 bits, so the time is O(log |n|), and only a few numbers are kept, so the space is O(1).

The smallest 32-bit exponent, -2³¹, has no 32-bit positive partner, so it must be flipped in a wider number. The solutions here do that.

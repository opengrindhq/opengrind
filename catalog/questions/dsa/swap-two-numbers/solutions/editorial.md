## Exclusive-or swap

The exclusive-or operation (`^`) has a useful property: applying the same value twice gives back the original. So three steps do the swap, using only `x` and `y` themselves:

1. `x ^= y`: `x` now holds both values combined.
2. `y ^= x`: `y` now holds the combination with the old `y` removed, which is the old `x`.
3. `x ^= y`: `x` now holds the combination with the old `x` removed, which is the old `y`.

Then return `[x, y]` as they now stand.

On the first example, `x = 3` and `y = 8`. In binary, 3 is `0011` and 8 is `1000`:

| Step | x | y |
|---|---|---|
| start | 3 (0011) | 8 (1000) |
| x ^= y | 11 (1011) | 8 (1000) |
| y ^= x | 11 (1011) | 3 (0011) |
| x ^= y | 8 (1000) | 3 (0011) |

The answer is `[8, 3]`.

This takes a constant number of steps and no extra space: O(1) time and O(1) space. Other tricks without a spare variable have limits. Multiplying the values overflows 32 bits near the largest inputs (a billion times a billion) and fails when a value is zero. Adding and subtracting fits in this question's range, but would overflow for larger values. The exclusive-or steps work for every value in range, including negative ones and equal ones.

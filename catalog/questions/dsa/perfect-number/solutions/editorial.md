## Try every divisor

Test each number from 1 up to `num - 1`. If it divides `num` with no remainder, add it to a running total. At the end, check whether the total equals `num`. This is correct and simple to write. But near the limit of 100,000,000 it means about a hundred million tests: O(n) time, O(1) space.

## Pairs up to the square root

Divisors come in pairs. If `d` divides `num`, then `num / d` divides it too, and the two multiply back to `num`. One member of every pair is at most the square root of `num`, so a loop that stops there still meets every pair.

For each divisor `d` the loop finds, add `d` and its partner `num / d`. When the two are the same number, add it once. Start the total at 1, because 1 always divides `num` and has no smaller partner to pair with.

Walk through `num = 496`. The loop runs `d` from 2 up to 22, since 22 × 22 = 484 and 23 × 23 = 529 is too big. It finds four divisors:

| d | Partner 496 / d | Added |
|---|---|---|
| 2 | 248 | 250 |
| 4 | 124 | 128 |
| 8 | 62 | 70 |
| 16 | 31 | 47 |

Start at 1. Then 1 + 250 + 128 + 70 + 47 = 496, so the answer is `true`.

The loop runs about the square root of `num` times: O(√n) time, O(1) space. At 100,000,000 that is about 10,000 steps.

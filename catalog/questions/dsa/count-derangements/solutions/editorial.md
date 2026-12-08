## Enumerate every arrangement

Try every arrangement of the `n` items, and count the ones where no item sits in its own place. This is correct, because it is the definition. But there are `n!` arrangements, so it is hopeless past about 10 items, and the answer for 3,000 items cannot be found this way at all.

## Recurse without remembering

The recurrence is `D(k) = (k - 1) * (D(k - 1) + D(k - 2))`, with `D(0) = 1` and `D(1) = 0`. Item `k` can go to any of the `k - 1` places that are not its own. The item that was in that place either takes `k`'s place, which leaves a smaller problem of `k - 2` items, or it does not, which leaves a problem of `k - 1` items. Coding the recurrence as it reads is correct, but each call makes two more calls on smaller sizes, so the same sizes are worked out again and again. The work grows like the Fibonacci numbers, about `1.618^n`.

## Build up from the smallest sizes

Compute the counts from the bottom up. Keep only the last two values, and reduce modulo `10^9 + 7` after each step. That is one loop of `n - 1` steps: O(n) time and O(1) space.

Walk through `n = 4`. Start with `D(0) = 1` and `D(1) = 0`. For `k = 2`, `1 * (0 + 1) = 1`. For `k = 3`, `2 * (1 + 0) = 2`. For `k = 4`, `3 * (2 + 1) = 9`. The answer is 9.

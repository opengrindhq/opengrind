## Rotate and add up each time

For each number of rotations `k` from 0 to `n - 1`, build the rotated array, which moves its last `k` elements to the front, and add up `i` times its `i`-th value. Keep the largest sum.

This is correct. But each rotation is a full pass over the array, so the total is O(n²) time, with O(n) space for the rotated copy.

## Update from the last rotation

Let `S` be the sum of all values. Compare `F(k)` with `F(k - 1)`. Every element except one moves one place later, so its weight rises by one. Those `n - 1` elements together add `S - v` to the total, where `v` is the value of the one exception.

The exception is the element that moves from the end to the front. Its weight falls from `n - 1` to `0`, so its contribution changes by `-(n - 1) · v`. Adding the two effects gives `(S - v) - (n - 1) · v = S - n · v`. So:

`F(k) = F(k - 1) + S - n · nums[n - k]`

Start from `F(0)`, apply this for `k = 1` to `n - 1`, and keep the largest value. That is one pass after the first sum: O(n) time, O(1) space.

Walk through `[5, 1, 1]`. Here `S = 7` and `F(0) = 0 + 1 + 2 = 3`. For `k = 1`, the element that moves is `nums[2] = 1`, so `F(1) = 3 + 7 - 3 × 1 = 7`. For `k = 2`, the element is `nums[1] = 1`, so `F(2) = 7 + 7 - 3 × 1 = 11`. The largest is 11.

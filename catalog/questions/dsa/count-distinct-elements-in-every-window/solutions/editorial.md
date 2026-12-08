## Rescan each window

For each start index, take the `k` values in that window and count the distinct ones. Keep a list of values seen so far and check each new value against it. A window costs up to `k` times `k` checks, and there are `n - k + 1` windows, so this is `O(n k^2)` time and `O(k)` space. With `n` at 10,000 it is far too slow for the largest inputs.

## Slide one step at a time

Neighbouring windows share `k - 1` values. Moving from the window at `i` to the window at `i + 1` removes one value on the left and adds one on the right. Keep a count for each value in the current window. Removing a value changes the distinct total only if its count drops to zero. Adding a value changes it only if its count was zero before.

So keep a map from value to count, and drop a key as soon as its count reaches zero. The number of keys is then the distinct count.

Walkthrough on `arr = [1, 2, 1, 3, 4, 2, 3]` with `k = 4`. The first window `[1, 2, 1, 3]` has counts of 2 for the value 1, 1 for the value 2 and 1 for the value 3, so the answer starts at 3.

Step one removes the 1 (its count goes from 2 to 1, so it stays) and adds 4. The map has four keys, so the answer is 4.

Step two removes the 2 (its count goes to zero, so the key goes) and adds 2 again. The keys are 1, 3, 4 and 2, so the answer is 4.

Step three removes the 1 (its count goes to zero) and adds 3 (its count goes from 1 to 2). The keys are 3, 4 and 2, so the answer is 3.

The result is `[3, 4, 4, 3]`.

Each index enters the window once and leaves once, and each is a constant-time map update. That is O(n) time, and the map holds at most `k` keys, so O(k) space.

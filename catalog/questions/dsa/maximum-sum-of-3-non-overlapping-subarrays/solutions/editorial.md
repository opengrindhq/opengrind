## Try every triple of windows

Work out the sum of every window of length `k`: there are `n - k + 1` of them. Then try every choice of three starts `a < b < c` where `b` is at least `k` after `a` and `c` is at least `k` after `b`, so the windows do not overlap. Keep the first choice with the largest total. Trying the starts in increasing order gives the dictionary order for free.

This is correct, but with about `n³ / 6` choices it is far too slow for 20,000 numbers: O(n³) time, O(n) space for the window sums.

## Best window on each side of every middle window

Fix the middle window `b`. The left window must start at or before `b - k`, and the right window must start at or after `b + k`. Those two choices do not depend on each other, so each can be found once for every position and then looked up.

Compute the window sums with prefix sums, so each one takes constant time. Then:

- `left[i]` is the earliest start of the best window that starts at or before `i`. Scan forward and move the record only when a window is strictly bigger.
- `right[i]` is the earliest start of the best window that starts at or after `i`. Scan backward and move the record when a window is at least as big, so ties land on the earlier start.

For each middle start `b` from `k` to `m - k - 1`, where `m = n - k + 1`, take `left[b - k]` and `right[b + k]`. Keep the largest total, moving only on a strict increase, so the earliest middle start wins a tie.

On the third example, `nums = [1, 5, 1, 1, 1, 1, 1, 1, 4]` with `k = 2`, the window sums are 6, 6, 2, 2, 2, 2, 2, 5. The best window on the left is always start 0 (sum 6). The best on the right is always start 7 (sum 5). The middle windows starting at 2 to 5 each add 2, so the total is 13, and the earliest middle start is 2. The answer is `[0, 2, 7]`.

Computing the sums, the two passes and the loop over middle starts each take linear time, so this is O(n) time and O(n) space.

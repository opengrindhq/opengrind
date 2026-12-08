## Check every subarray

Take each start position in turn. From there, extend the subarray one element at a time, counting values as you go. The moment some value's count goes over `k`, stop, because every longer subarray from this start is bad too. Keep the longest good length seen.

This is correct. It is O(n²) time in the worst case, because each start can scan far to the right, and O(n) space for the counts.

## Slide a window with counts

Keep one window, from `left` to `right`, and a count of each value inside it. Move `right` forward one element at a time and add that element's count.

Only the value just added can now be over `k`. If it is, move `left` forward, uncounting each element as it leaves, until that value's count is back to `k`. Then measure the window. Every element enters the window once and leaves it at most once, so the work is linear.

Walk through example 1, `nums = [4, 4, 1, 4, 2]`, `k = 2`:

| right | value added | window | count of that value | best |
|---|---|---|---|---|
| 0 | 4 | [4] | 1 | 1 |
| 1 | 4 | [4, 4] | 2 | 2 |
| 2 | 1 | [4, 4, 1] | 1 | 3 |
| 3 | 4 | [4, 4, 1, 4] has three 4s, so drop the first 4: [4, 1, 4] | 2 | 3 |
| 4 | 2 | [4, 1, 4, 2] | 1 | 4 |

The answer is 4.

Cost: O(n) time, since each element is added and removed once. O(n) space for the counts in the worst case.
